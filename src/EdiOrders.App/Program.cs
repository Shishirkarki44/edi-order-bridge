using EdiOrders.Core;

// Read the file
var text = File.ReadAllText(args[0]);

// Split it into segments
var segments = EdiParser.Parse(text);

// Show each segment
foreach (var s in segments)
    Console.WriteLine($"{s.Tag}: {string.Join(" | ", s.Elements)}");

// Show the count
Console.WriteLine($"Total: {segments.Count}");

// Build and show the order
var order = OrderMapper.Map(segments);
var total = order.Lines.Sum(l => l.Quantity * l.Price);
Console.WriteLine($"Order {order.Number}, {order.Lines.Count} lines, total {total:0.00}");
Console.WriteLine($"Buyer {order.Buyer}, supplier {order.Supplier}");