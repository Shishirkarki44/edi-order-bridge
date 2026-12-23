namespace EdiOrders.Core;

// Turns EDI text into segments
public static class EdiParser
{
    public static List<Segment> Parse(string text)
    {
        // Holds the finished segments
        var segments = new List<Segment>();

        // Remove line breaks
        text = text.Replace("\r", "").Replace("\n", "");

        // Cut into pieces at each '
        string[] pieces = text.Split('\'', StringSplitOptions.RemoveEmptyEntries);

        // Go through each piece
        foreach (var piece in pieces)
        {
            // Cut the piece at each +
            string[] parts = piece.Split('+');

            // First part is the tag, the rest are elements
            string tag = parts[0];
            List<string> elements = parts.Skip(1).ToList();

            // Add the segment to the list
            segments.Add(new Segment(tag, elements));
        }
        return segments;
    }
}