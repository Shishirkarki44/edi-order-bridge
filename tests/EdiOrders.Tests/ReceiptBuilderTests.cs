using EdiOrders.Core;

namespace EdiOrders.Tests;

public class ReceiptBuilderTests
{
    private static Order SampleOrder(string itemCode) => new()
    {
        Number = "PO10001",
        Buyer = "BUYER01",
        Supplier = "SUPPLIER01",
        Lines = { new OrderLine { Number = 1, ItemCode = itemCode, Quantity = 10, Price = 12.50m } }
    };

    [Fact]
    public void Special_characters_are_made_safe()
    {
        var html = ReceiptBuilder.Build(SampleOrder("<b>TEA</b>"));

        Assert.DoesNotContain("<b>TEA</b>", html);
    }
    [Fact]
    public void Receipt_shows_the_total()
    {
        var html = ReceiptBuilder.Build(SampleOrder("<b>ITEM-A</b>"));
        Assert.Contains("Total</span><span>$125.00", html);
    }
}