namespace EdiOrders.Core;

// Reads an EDIFACT order
public class EdifactOrderReader : IOrderReader
{
    public string Format => "EDIFACT";
    public Order Read(string text)
    {
        var order = OrderMapper.Map(EdiParser.Parse(text));
        return order;
    }
}