using Control.Logic;
using Control.Models.Entities;

namespace Control.Tests.Parsing;

public class AnexoGridGroupingTests
{
    [Fact]
    public void AddOrMergeAnexoItem_GroupItems_SumsParsedQuantity()
    {
        var items = new List<ItemAnexo>();

        Functions.AddOrMergeAnexoItem(items, Item("A1", "SN1", "01/01/2030", 2m), true);
        Functions.AddOrMergeAnexoItem(items, Item("A1", "SN1", "01/01/2030", 3m), true);

        Assert.Single(items);
        Assert.Equal(5m, items[0].Quantity);
    }

    [Fact]
    public void AddOrMergeAnexoItem_GroupItems_KeepsDifferentDueDatesSeparate()
    {
        var items = new List<ItemAnexo>();

        Functions.AddOrMergeAnexoItem(items, Item("A1", "SN1", "01/01/2030", 2m), true);
        Functions.AddOrMergeAnexoItem(items, Item("A1", "SN1", "02/01/2030", 3m), true);

        Assert.Equal(2, items.Count);
        Assert.Equal(2m, items[0].Quantity);
        Assert.Equal(3m, items[1].Quantity);
    }

    [Fact]
    public void AddOrMergeAnexoItem_GroupItemsFalse_KeepsSeparateRows()
    {
        var items = new List<ItemAnexo>();

        Functions.AddOrMergeAnexoItem(items, Item("A1", "SN1", "01/01/2030", 2m), false);
        Functions.AddOrMergeAnexoItem(items, Item("A1", "SN1", "01/01/2030", 3m), false);

        Assert.Equal(2, items.Count);
        Assert.Equal(2m, items[0].Quantity);
        Assert.Equal(3m, items[1].Quantity);
    }

    private static ItemAnexo Item(string code, string serial, string dueDate, decimal quantity) =>
        new(code, "", serial, quantity, dueDate);
}
