using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Scheduling;
using VetCare.Services.Validation;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias del horario de atención, la máquina de estados y la validación de configuración.</summary>
[TestClass]
public sealed class BusinessHoursAndStatusTests
{
    /// <summary>Instancia del validador bajo prueba.</summary>
    private readonly ScheduleValidator _validator = new();

    /// <summary>Una cita completa dentro del horario es válida.</summary>
    [TestMethod]
    public void IsWithinBusinessHours_InsideHours_ReturnsTrue()
    {
        ScheduleSlot slot = ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 10, 0, 0), 60);
        Assert.IsTrue(_validator.IsWithinBusinessHours(slot, "08:00", "20:00"));
    }

    /// <summary>Una cita que empieza antes de abrir es inválida.</summary>
    [TestMethod]
    public void IsWithinBusinessHours_BeforeOpening_ReturnsFalse()
    {
        ScheduleSlot slot = ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 7, 30, 0), 60);
        Assert.IsFalse(_validator.IsWithinBusinessHours(slot, "08:00", "20:00"));
    }

    /// <summary>Una cita que termina después del cierre es inválida aunque empiece dentro del horario.</summary>
    [TestMethod]
    public void IsWithinBusinessHours_EndsAfterClosing_ReturnsFalse()
    {
        ScheduleSlot slot = ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 19, 30, 0), 60);
        Assert.IsFalse(_validator.IsWithinBusinessHours(slot, "08:00", "20:00"));
    }

    /// <summary>Los límites exactos (abre 08:00, termina 20:00) son válidos.</summary>
    [TestMethod]
    public void IsWithinBusinessHours_ExactBoundaries_ReturnsTrue()
    {
        Assert.IsTrue(_validator.IsWithinBusinessHours(ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 8, 0, 0), 60), "08:00", "20:00"));
        Assert.IsTrue(_validator.IsWithinBusinessHours(ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 19, 0, 0), 60), "08:00", "20:00"));
    }

    /// <summary>Una cita que cruza la medianoche nunca cabe en el horario.</summary>
    [TestMethod]
    public void IsWithinBusinessHours_CrossesMidnight_ReturnsFalse()
    {
        ScheduleSlot slot = ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 23, 30, 0), 60);
        Assert.IsFalse(_validator.IsWithinBusinessHours(slot, "00:00", "23:59"));
    }

    /// <summary>Un horario mal configurado no bloquea la operación.</summary>
    [TestMethod]
    public void IsWithinBusinessHours_InvalidConfiguration_DoesNotBlock()
    {
        ScheduleSlot slot = ScheduleSlot.Create(1, new DateTime(2026, 12, 7, 3, 0, 0), 60);
        Assert.IsTrue(_validator.IsWithinBusinessHours(slot, "abc", "20:00"));
    }

    /// <summary>Matriz completa de transiciones de estatus permitidas y prohibidas.</summary>
    [TestMethod]
    [DataRow(ServiceStatus.Pendiente, ServiceStatus.EnProceso, true)]
    [DataRow(ServiceStatus.Pendiente, ServiceStatus.Cancelada, true)]
    [DataRow(ServiceStatus.Pendiente, ServiceStatus.Finalizada, false)]
    [DataRow(ServiceStatus.EnProceso, ServiceStatus.Finalizada, true)]
    [DataRow(ServiceStatus.EnProceso, ServiceStatus.Cancelada, true)]
    [DataRow(ServiceStatus.EnProceso, ServiceStatus.Pendiente, false)]
    [DataRow(ServiceStatus.Finalizada, ServiceStatus.Cancelada, false)]
    [DataRow(ServiceStatus.Cancelada, ServiceStatus.Finalizada, false)]
    [DataRow(ServiceStatus.Cancelada, ServiceStatus.EnProceso, false)]
    public void CanTransition_Matrix_IsEnforced(ServiceStatus from, ServiceStatus to, bool expected)
        => Assert.AreEqual(expected, OrderStatusRules.CanTransition(from, to));

    /// <summary>Sólo las órdenes pendientes pueden reprogramarse.</summary>
    [TestMethod]
    public void CanReschedule_OnlyPending()
    {
        Assert.IsTrue(OrderStatusRules.CanReschedule(ServiceStatus.Pendiente));
        Assert.IsFalse(OrderStatusRules.CanReschedule(ServiceStatus.EnProceso));
        Assert.IsFalse(OrderStatusRules.CanReschedule(ServiceStatus.Finalizada));
    }

    /// <summary>La configuración por defecto (con cadena de conexión) es válida.</summary>
    [TestMethod]
    public void ValidateSettings_Defaults_AreValid()
    {
        var settings = new AppSettings { ConnectionString = "Server=.;Database=VetCareDB;Integrated Security=True;" };
        Assert.AreEqual(0, BusinessValidator.ValidateSettings(settings).Count);
    }

    /// <summary>Detecta horario invertido, tasas fuera de rango, duración y moneda inválidas.</summary>
    [TestMethod]
    public void ValidateSettings_InvalidValues_ReturnsResourceKeys()
    {
        var settings = new AppSettings
        {
            ConnectionString = "x",
            OpenTime = "20:00",
            CloseTime = "08:00",
            TaxRate = 16m,
            AppointmentDurationMinutes = 0,
            Currency = "PESOS"
        };

        IReadOnlyList<string> errors = BusinessValidator.ValidateSettings(settings);

        CollectionAssert.Contains(errors.ToList(), "Val.OpenBeforeClose");
        CollectionAssert.Contains(errors.ToList(), "Val.RateOutOfRange");
        CollectionAssert.Contains(errors.ToList(), "Val.InvalidDuration");
        CollectionAssert.Contains(errors.ToList(), "Val.InvalidCurrency");
    }

    /// <summary>Un formato de hora inválido se reporta con su clave.</summary>
    [TestMethod]
    public void ValidateSettings_BadTimeFormat_ReturnsKey()
    {
        var settings = new AppSettings { ConnectionString = "x", OpenTime = "8am" };
        CollectionAssert.Contains(BusinessValidator.ValidateSettings(settings).ToList(), "Val.InvalidTimeFormat");
    }
}
