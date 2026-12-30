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

    // The same order with a second line
    private const string TwoLineOrder =
        ValidOrder +
        "LIN+2++ITEM-B:SA'" +
        "QTY+21:5'" +
        "PRI+AAA:8.00'";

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

    [Fact]
    public void Valid_file_gives_correct_lines()
    {
        var order = OrderMapper.Map(EdiParser.Parse(TwoLineOrder));

        Assert.Equal(2, order.Lines.Count);
        Assert.Equal(10, order.Lines[0].Quantity);

        // YOUR TURN: check the second line's quantity
        Assert.Equal(5, order.Lines[1].Quantity);
        // YOUR TURN: check the second line's price
        Assert.Equal(8.00m, order.Lines[1].Price);

        Assert.Equal("ITEM-A", order.Lines[0].ItemCode);
        Assert.Equal("ITEM-B", order.Lines[1].ItemCode);
    }

    [Fact]
    public void Missing_order_number_gives_clear_error()
    {
        // Remove the order number segment
        var text = ValidOrder.Replace("BGM+220+PO10001+9'", "");

        var error = Assert.Throws<FormatException>(
            () => OrderMapper.Map(EdiParser.Parse(text)));

        Assert.Equal("Order number is missing", error.Message);
    }

    [Fact]
    public void Wrong_line_count_gives_clear_error()
    {
        // Says 3 lines but only has 2
        var text = TwoLineOrder + "CNT+2:3'";

        var error = Assert.Throws<FormatException>(
            () => OrderMapper.Map(EdiParser.Parse(text)));

        Assert.Equal("Line count does not match", error.Message);
    }

    [Fact]
    public void Escaped_character_is_kept_as_text()
    {
        var text = ValidOrder.Replace("ITEM-A", "COFFEE?+MILK");

        var order = OrderMapper.Map(EdiParser.Parse(text));

        Assert.Equal("COFFEE+MILK", order.Lines[0].ItemCode);
    }

}