namespace EdiOrders.Core;

// One full order
public class Order
{
    public string Number { get; set; } = "";
    public DateOnly Date { get; set; }
    public string Buyer { get; set; } = "";
    public string Supplier { get; set; } = "";
    public List<OrderLine> Lines { get; set; } = new();
}

// One product on the order
public class OrderLine
{
    public int Number { get; set; }
    public string ItemCode { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal Price { get; set; }
}