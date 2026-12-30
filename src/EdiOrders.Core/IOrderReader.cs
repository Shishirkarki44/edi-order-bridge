namespace EdiOrders.Core;

// Every reader turns text into an order
public interface IOrderReader
{
    // The name of the format, such as XML
    string Format { get; }
    Order Read(string text);
}