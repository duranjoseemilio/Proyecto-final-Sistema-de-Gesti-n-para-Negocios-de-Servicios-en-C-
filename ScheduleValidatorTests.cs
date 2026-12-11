using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Scheduling;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias del algoritmo de no-solapamiento de agenda.</summary>
[TestClass]
public sealed class ScheduleValidatorTests
{
    /// <summary>Instancia del validador bajo prueba.</summary>
    private readonly ScheduleValidator _validator = new();

    /// <summary>Una cita del día anterior que cruza la medianoche se detecta como conflicto.</summary>
    [TestMethod]
    public void FindConflicts_PreviousDayCrossingMidnight_ReturnsConflict()
    {
        ScheduleSlot existing = ScheduleSlot.Create(1, new DateTime(2026, 11, 25, 23, 30, 0), 60, 9);
        ScheduleSlot candidate = ScheduleSlot.Create(1, new DateTime(2026, 11, 26, 0, 0, 0), 60);

        Assert.IsTrue(_validator.HasOverlap(candidate, new[] { existing }));
    }

    /// <summary>Dos citas del mismo técnico que se cortan deben detectarse.</summary>
    [TestMethod]
    public void FindConflicts_OverlappingSameTechnician_ReturnsConflict()
    {
        DateTime start = new(2026, 11, 26, 10, 0, 0);
        ScheduleSlot candidate = ScheduleSlot.Create(1, start, 60);
        ScheduleSlot existing = ScheduleSlot.Create(1, start.AddMinutes(30), 60, 7);

        IReadOnlyList<ScheduleSlot> conflicts = _validator.FindConflicts(candidate, new[] { existing });

        Assert.AreEqual(1, conflicts.Count);
        Assert.IsTrue(_validator.HasOverlap(candidate, new[] { existing }));
    }

    /// <summary>Que una cita empiece justo cuando termina la otra no es solapamiento.</summary>
    [TestMethod]
    public void FindConflicts_TouchingBoundaries_DoesNotConflict()
    {
        DateTime start = new(2026, 11, 26, 10, 0, 0);
        ScheduleSlot candidate = ScheduleSlot.Create(1, start.AddHours(1), 60);
        ScheduleSlot existing = ScheduleSlot.Create(1, start, 60, 7);

        Assert.AreEqual(0, _validator.FindConflicts(candidate, new[] { existing }).Count);
    }

    /// <summary>Citas de técnicos distintos nunca compiten por el mismo horario.</summary>
    [TestMethod]
    public void FindConflicts_DifferentTechnician_DoesNotConflict()
    {
        DateTime start = new(2026, 11, 26, 10, 0, 0);
        ScheduleSlot candidate = ScheduleSlot.Create(1, start, 60);
        ScheduleSlot existing = ScheduleSlot.Create(2, start.AddMinutes(15), 60, 7);

        Assert.IsFalse(_validator.HasOverlap(candidate, new[] { existing }));
    }

    /// <summary>Al reprogramar, la propia orden se excluye de los conflictos.</summary>
    [TestMethod]
    public void FindConflicts_ReschedulingSameOrder_IgnoresOwnSlot()
    {
        DateTime start = new(2026, 11, 26, 10, 0, 0);
        ScheduleSlot candidate = ScheduleSlot.Create(1, start.AddMinutes(30), 60, orderId: 7);
        ScheduleSlot ownSlot = ScheduleSlot.Create(1, start, 60, orderId: 7);

        Assert.AreEqual(0, _validator.FindConflicts(candidate, new[] { ownSlot }).Count);
    }

    /// <summary>El constructor de intervalos calcula correctamente el fin.</summary>
    [TestMethod]
    public void BuildCandidate_UsesConfiguredDuration()
    {
        DateTime start = new(2026, 11, 26, 10, 0, 0);
        ScheduleSlot slot = _validator.BuildCandidate(3, start, 45, 9);

        Assert.AreEqual(start.AddMinutes(45), slot.End);
        Assert.AreEqual(9, slot.OrderId);
    }
}
