using System.Globalization;

namespace EdiOrders.Core;

// Turns segments into an order
public static class OrderMapper
{
    public static Order Map(List<Segment> segments)
    {
        var order = new Order();
        // Line count the file says it has
        int? expectedLines = null;

        foreach (var s in segments)
        {
            switch (s.Tag)
            {
                // Order number
                case "BGM":
                    order.Number = s.Elements[1];
                    break;

                // Order date
                case "DTM" when s.Elements[0].StartsWith("137:"):
                    order.Date = DateOnly.ParseExact(
                        EdiText.GetPart(s.Elements[0], 1), "yyyyMMdd", CultureInfo.InvariantCulture);
                    break;

                // Buyer code
                case "NAD" when s.Elements[0] == "BY":
                    order.Buyer = EdiText.GetPart(s.Elements[1], 0);
                    break;

                // YOUR TURN: supplier code
                case "NAD" when s.Elements[0] == "SU":
                    order.Supplier = EdiText.GetPart(s.Elements[1], 0);
                    break;

                // Start a new order line
                case "LIN":
                    order.Lines.Add(new OrderLine
                    {
                        Number = int.Parse(s.Elements[0]),
                        ItemCode = EdiText.GetPart(s.Elements[2], 0)
                    });
                    break;

                // Quantity for the latest line
                case "QTY" when s.Elements[0].StartsWith("21:"):
                    order.Lines.Last().Quantity = decimal.Parse(
                        EdiText.GetPart(s.Elements[0], 1), CultureInfo.InvariantCulture);
                    break;

                // YOUR TURN: price for the latest line
                case "PRI" when s.Elements[0].StartsWith("AAA:"):
                    order.Lines.Last().Price = decimal.Parse(
                        EdiText.GetPart(s.Elements[0], 1), CultureInfo.InvariantCulture);
                    break;

                // Expected number of lines
                case "CNT" when s.Elements[0].StartsWith("2:"):
                    expectedLines = int.Parse(EdiText.GetPart(s.Elements[0], 1));
                    break;
            }
        }

        // Stop if key details are missing
        if (order.Number == "") throw new FormatException("Order number is missing");
        if (order.Buyer == "") throw new FormatException("Buyer is missing");
        if (expectedLines != null && expectedLines != order.Lines.Count) throw new FormatException("Line count does not match");
        return order;
    }
}