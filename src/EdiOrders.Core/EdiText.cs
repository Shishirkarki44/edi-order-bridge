using System.Text;
using System.Text.RegularExpressions;

namespace EdiOrders.Core;

// Splits EDI text safely
public static class EdiText
{
    // Cuts at the separator, unless a ? comes before it
    public static List<string> Split(string text, char separator)
    {
        var parts = new List<string>();
        var current = new StringBuilder();

        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '?' && i + 1 < text.Length)
            {
                // Keep the ? and the character after it
                current.Append(text[i]).Append(text[i + 1]);
                i++;
            }
            else if (text[i] == separator)
            {
                // End of this part, start the next
                parts.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(text[i]);
            }
        }

        parts.Add(current.ToString());
        return parts;
    }

    // Gets one value between the colons, without the ?
    public static string GetPart(string element, int index)
    {
        var part = Split(element, ':')[index];
        return Regex.Replace(part, @"\?(.)", "$1");
    }
}