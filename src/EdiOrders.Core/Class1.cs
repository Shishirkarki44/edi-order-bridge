namespace EdiOrders.Core;

// One piece of the EDI file
public class Segment
{
    // The label, such as BGM
    public string Tag { get; }

    // The values after the label
    public List<string> Elements { get; }

    // Fills in the label and values
    public Segment(string tag, List<string> elements)
    {
        Tag = tag;
        Elements = elements;
    }
}