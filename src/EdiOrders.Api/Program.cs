using System.Collections.Concurrent;
using EdiOrders.Core;

var app = WebApplication.CreateBuilder(args).Build();

// Holds orders while the API is running
var orders = new ConcurrentDictionary<string, Order>();

// Hand in an order
app.MapPost("/orders", (Order order) =>
{
    try
    {
        OrderValidator.Validate(order);
    }
    catch (FormatException ex)
    {
        // 400 means the order has a problem
        return Results.BadRequest(new { error = ex.Message });
    }

    orders[order.Number] = order;

    // 201 means the order was accepted
    return Results.Created($"/orders/{order.Number}", order);
});

// Look up an order
app.MapGet("/orders/{number}", (string number) =>
    orders.TryGetValue(number, out var order)
        ? Results.Ok(order)
        : Results.NotFound());
// show the receipt
app.MapGet("/orders/{number}/receipt", (string number) =>
    orders.TryGetValue(number, out var order)
        ? Results.Content(ReceiptBuilder.Build(order), "text/html")
        : Results.NotFound());

app.Run();