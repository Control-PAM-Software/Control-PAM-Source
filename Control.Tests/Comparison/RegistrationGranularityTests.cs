using Control.Models.Entities;
using Control.Models.Responses;

namespace Control.Tests.Comparison;

/// <summary>
/// Caso reportado en Accesorios AB: el Anexo viene agrupado (5 + 5 + 20)
/// pero la pestaña Productos se pickeó sin unificar (30 filas de cantidad 1).
/// El comparador debe reconciliar por unidades y no marcar "Diferencias en Cantidad".
/// </summary>
public class RegistrationGranularityTests
{
    private static ItemAnexo Item(string code, string serial, decimal qty, string dueDate = "01/01/2030")
        => new ItemAnexo(code, "Desc", serial, qty, dueDate);

    [Fact]
    public void CompareLists_AnnexGrouped_ProductsSplitIntoUnits_HasNoQuantityMismatch()
    {
        var expected = new List<ItemAnexo>
        {
            Item("CI-5320-003", "310078211", 5),
            Item("CI-5320-003", "310078211", 5),
            Item("CI-5320-008", "310127077", 20),
        };

        var received = new List<ItemAnexo>();
        received.AddRange(Enumerable.Repeat(Item("CI-5320-003", "310078211", 1), 10));
        received.AddRange(Enumerable.Repeat(Item("CI-5320-008", "310127077", 1), 20));

        var result = InventoryComparer.CompareLists(expected, received);

        Assert.Equal(30, result.CorrectItems.Sum(x => x.Quantity));
        Assert.Empty(result.MismatchedItems);
        Assert.Empty(result.MissingItems);
        Assert.Empty(result.ExtraItems);
        Assert.True(result.IsComparisonCorrect());
    }

    [Fact]
    public void CompareLists_BothSidesGrouped_HasNoQuantityMismatch()
    {
        var expected = new List<ItemAnexo>
        {
            Item("CI-5320-003", "310078211", 5),
            Item("CI-5320-003", "310078211", 5),
            Item("CI-5320-008", "310127077", 20),
        };

        var received = new List<ItemAnexo>
        {
            Item("CI-5320-003", "310078211", 10),
            Item("CI-5320-008", "310127077", 20),
        };

        var result = InventoryComparer.CompareLists(expected, received);

        Assert.Equal(30, result.CorrectItems.Sum(x => x.Quantity));
        Assert.Empty(result.MismatchedItems);
        Assert.Empty(result.MissingItems);
        Assert.Empty(result.ExtraItems);
        Assert.True(result.IsComparisonCorrect());
    }

    [Fact]
    public void CompareLists_ProductsSplitIntoUnits_StillDetectsRealQuantityDifference()
    {
        var expected = new List<ItemAnexo>
        {
            Item("CI-5320-003", "310078211", 5),
            Item("CI-5320-008", "310127077", 20),
        };

        var received = new List<ItemAnexo>();
        received.AddRange(Enumerable.Repeat(Item("CI-5320-003", "310078211", 1), 4));
        received.AddRange(Enumerable.Repeat(Item("CI-5320-008", "310127077", 1), 20));

        var result = InventoryComparer.CompareLists(expected, received);

        Assert.Empty(result.MismatchedItems);
        Assert.Single(result.MissingItems);
        Assert.Equal(1, result.MissingItems[0].Quantity);
        Assert.Equal("CI-5320-003", result.MissingItems[0].CodItem);
        Assert.False(result.IsComparisonCorrect());
    }

    [Fact]
    public void CompareLists_ProductsSplitIntoUnits_StillDetectsSerialDifference()
    {
        var expected = new List<ItemAnexo> { Item("CI-5320-008", "310127077", 2) };

        var received = new List<ItemAnexo>
        {
            Item("CI-5320-008", "310127077", 1),
            Item("CI-5320-008", "OTRA-SERIE", 1),
        };

        var result = InventoryComparer.CompareLists(expected, received);

        Assert.Single(result.CorrectItems);
        Assert.Single(result.MismatchedItems);
        Assert.True(result.MismatchedItems[0].SerialNumberDiffers);
        Assert.Empty(result.MissingItems);
        Assert.Empty(result.ExtraItems);
    }
}
