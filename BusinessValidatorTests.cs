using Microsoft.VisualStudio.TestTools.UnitTesting;
using VetCare.Domain;
using VetCare.Services.Validation;

namespace VetCare.Tests;

/// <summary>Pruebas unitarias de las validaciones de negocio.</summary>
[TestClass]
public sealed class BusinessValidatorTests
{
    /// <summary>Un cliente válido no produce errores.</summary>
    [TestMethod]
    public void ValidateClient_ValidData_ReturnsEmpty()
    {
        var client = new Client(0, "Ana Torres", "555-0103", "ana@example.com", "Centro", true);

        Assert.AreEqual(0, BusinessValidator.ValidateClient(client).Count);
    }

    /// <summary>Nombre ausente y correo mal formado se reportan con claves de recursos.</summary>
    [TestMethod]
    public void ValidateClient_InvalidData_ReturnsResourceKeys()
    {
        var client = new Client(0, "   ", "123", "correo-invalido", string.Empty, true);
        IReadOnlyList<string> errors = BusinessValidator.ValidateClient(client);

        CollectionAssert.Contains(errors.ToArray(), "Val.ClientNameRequired");
        CollectionAssert.Contains(errors.ToArray(), "Val.InvalidEmail");
        CollectionAssert.Contains(errors.ToArray(), "Val.InvalidPhone");
    }

    /// <summary>Una orden sin líneas se rechaza.</summary>
    [TestMethod]
    public void ValidateOrder_WithoutDetails_ReturnsError()
    {
        var order = new ServiceOrder
        {
            ClientId = 1,
            PetId = 1,
            TechnicianId = 1,
            ScheduledAt = new DateTime(2026, 11, 26, 10, 0, 0)
        };

        CollectionAssert.Contains(BusinessValidator.ValidateOrder(order).ToArray(), "Val.OrderNeedsItems");
    }
}
