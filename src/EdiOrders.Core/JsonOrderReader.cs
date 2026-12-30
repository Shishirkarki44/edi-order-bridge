using System.Text.Json;

namespace EdiOrders.Core;

// Reads a JSON order
public class JsonOrderReader : IOrderReader
{
    public string Format => "JSON";
    public Order Read(string text)
    {
        var order = JsonSerializer.Deserialize<Order>(text, JsonSerializerOptions.Web);
        if (order == null)
            throw new FormatException("The JSON file is empty");

        OrderValidator.Validate(order);
        return order;
    }
}