namespace EdiOrders.Core;

// Rules every order must pass
public static class OrderValidator
{
    public static void Validate(Order order)
    {
        if (string.IsNullOrWhiteSpace(order.Number))
            throw new FormatException("Order number is missing");

        if (string.IsNullOrWhiteSpace(order.Buyer))
            throw new FormatException("Buyer is missing");

        if (order.Lines.Count == 0)
            throw new FormatException("Order has no lines");
    }
}