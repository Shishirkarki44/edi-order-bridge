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