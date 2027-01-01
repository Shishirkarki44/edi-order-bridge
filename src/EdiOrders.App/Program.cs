using EdiOrders.Core;

// Pick the right reader and read the order
var path = args[0];
var reader = OrderReaderFactory.ForFile(path);
var order = reader.Read(File.ReadAllText(path));

// Show where it came from
Console.WriteLine($"{reader.Format} file processed: {Path.GetFileName(path)}");

// Show the order
Console.WriteLine($"Order {order.Number} from {order.Buyer}");
foreach (var line in order.Lines)
    Console.WriteLine($"  {line.Quantity} x {line.ItemCode} at {line.Price:0.00}");

// Show the total
var total = order.Lines.Sum(l => l.Quantity * l.Price);
Console.WriteLine($"Total: {total:0.00}");

// Save the receipt
Directory.CreateDirectory("receipts");
var receiptPath = Path.Combine("receipts", $"{order.Number}.html");
File.WriteAllText(receiptPath, ReceiptBuilder.Build(order));
Console.WriteLine($"Receipt saved: {receiptPath}");