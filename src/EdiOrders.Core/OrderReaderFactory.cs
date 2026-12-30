namespace EdiOrders.Core;

// Picks a reader from the file type
public static class OrderReaderFactory
{
    public static IOrderReader ForFile(string path)
    {
        var extension = Path.GetExtension(path).ToLowerInvariant();

        return extension switch
        {
            ".edi" => new EdifactOrderReader(),
            ".json" => new JsonOrderReader(),
            ".xml" => new XmlOrderReader(),
            _ => throw new NotSupportedException($"File type '{extension}' is not supported")
        };
    }
}