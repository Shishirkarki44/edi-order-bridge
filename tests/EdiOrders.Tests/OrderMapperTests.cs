using EdiOrders.Core;

namespace EdiOrders.Tests;

public class OrderMapperTests
{
    // A small valid order
    private const string ValidOrder =
        "BGM+220+PO10001+9'" +
        "DTM+137:20261223:102'" +
        "NAD+BY+BUYER01::92'" +
        "NAD+SU+SUPPLIER01::92'" +
        "LIN+1++ITEM-A:SA'" +
        "QTY+21:10'" +
        "PRI+AAA:12.50'";

    [Fact]
    public void Valid_file_gives_correct_order_details()
    {
        // Run the code
        var order = OrderMapper.Map(EdiParser.Parse(ValidOrder));

        // Check the result
        Assert.Equal("PO10001", order.Number);
        Assert.Equal(new DateOnly(2026, 12, 23), order.Date);

        Assert.Equal("BUYER01", order.Buyer);
        Assert.Equal("SUPPLIER01", order.Supplier);
    }
}