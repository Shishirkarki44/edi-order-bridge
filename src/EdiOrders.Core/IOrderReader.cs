namespace EdiOrders.Core;

// Every reader turns text into an order
public interface IOrderReader
{
    Order Read(string text);
}