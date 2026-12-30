using System.Globalization;
using System.Xml.Linq;

namespace EdiOrders.Core;

// Reads an XML order
public class XmlOrderReader : IOrderReader
{
    public string Format => "XML";
    public Order Read(string text)
    {
        // The outer <Order> tag
        var root = XDocument.Parse(text).Root!;

        var order = new Order
        {
            Number = GetText(root, "Number"),
            Date = DateOnly.ParseExact(
                GetText(root, "Date"), "yyyy-MM-dd", CultureInfo.InvariantCulture),
            Buyer = GetText(root, "Buyer"),
            Supplier = GetText(root, "Supplier")

        };

        // Go through each <Line>
        foreach (var line in root.Descendants("Line"))
        {
            order.Lines.Add(new OrderLine
            {
                Number = int.Parse(line.Attribute("number")?.Value
                    ?? throw new FormatException("Line number is missing")),
                ItemCode = GetText(line, "ItemCode"),
                Quantity = decimal.Parse(
                    GetText(line, "Quantity"), CultureInfo.InvariantCulture),
                Price = decimal.Parse(GetText(line, "Price"), CultureInfo.InvariantCulture)
            });
        }
        // Check the order is complete
        OrderValidator.Validate(order);
        return order;
    }

    // Gets the text inside a tag, or stops if it's missing
    private static string GetText(XElement parent, string name)
    {
        var value = parent.Element(name)?.Value;
        if (string.IsNullOrWhiteSpace(value))
            throw new FormatException($"{name} is missing");
        return value;
    }
}