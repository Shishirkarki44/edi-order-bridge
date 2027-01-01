using System.Net;
using System.Text;

namespace EdiOrders.Core;

// Turns an order into a web page receipt
public static class ReceiptBuilder
{
    public static string Build(Order order)
    {
        // One table row for each line
        var rows = new StringBuilder();
        foreach (var line in order.Lines)
        {
            var lineTotal = line.Quantity * line.Price;
            rows.Append($"<tr><td>{Safe(line.ItemCode)}</td><td>{line.Quantity}</td>");
            rows.Append($"<td>${line.Price:0.00}</td><td>${lineTotal:0.00}</td></tr>");
        }

        var total = order.Lines.Sum(l => l.Quantity * l.Price);

        return $$"""
    <!DOCTYPE html>
    <html lang="en">
    <head>
      <meta charset="utf-8">
      <meta name="viewport" content="width=device-width, initial-scale=1">
      <title>Order {{Safe(order.Number)}}</title>
      <style>
        :root { --accent: #0f766e; --text: #1f2937; --muted: #6b7280; --line: #e5e7eb; }
        * { box-sizing: border-box; }
        body { margin: 0; padding: 40px 16px; background: #f3f4f6; color: var(--text);
               font-family: "Segoe UI", system-ui, sans-serif; }
        .card { max-width: 720px; margin: 0 auto; background: white; border-radius: 16px;
                overflow: hidden; box-shadow: 0 8px 30px rgba(0, 0, 0, 0.08); }
        header { background: var(--accent); color: white; padding: 28px 32px;
                 display: flex; justify-content: space-between; align-items: center;
                 print-color-adjust: exact; -webkit-print-color-adjust: exact; }
        h1 { margin: 0; font-size: 24px; }
        .number { font-size: 18px; font-weight: 600; }
        main { padding: 32px; }
        .details { display: grid; grid-template-columns: repeat(3, 1fr); gap: 16px; }
        .label { font-size: 13px; color: var(--muted); margin-bottom: 4px; }
        .value { font-weight: 600; }
        table { width: 100%; border-collapse: collapse; margin-top: 32px; }
        th { font-size: 13px; color: var(--muted); text-align: left; }
        th, td { padding: 14px 0; border-bottom: 1px solid var(--line); }
        th:nth-child(n+2), td:nth-child(n+2) { text-align: right; }
        .total { display: flex; justify-content: space-between; align-items: center;
                 margin-top: 24px; font-size: 24px; font-weight: 700; }
        .note { margin-top: 32px; font-size: 13px; color: var(--muted); }
        @media print {
          body { background: white; padding: 0; }
          .card { box-shadow: none; }
        }
      </style>
    </head>
    <body>
      <div class="card">
        <header>
          <h1>Order receipt</h1>
          <div class="number">{{Safe(order.Number)}}</div>
        </header>
        <main>
          <div class="details">
            <div><div class="label">Order date</div><div class="value">{{order.Date:d MMMM yyyy}}</div></div>
            <div><div class="label">Buyer</div><div class="value">{{Safe(order.Buyer)}}</div></div>
            <div><div class="label">Supplier</div><div class="value">{{Safe(order.Supplier)}}</div></div>
          </div>
          <table>
            <tr><th>Item</th><th>Quantity</th><th>Price</th><th>Line total</th></tr>
            {{rows}}
          </table>
          <div class="total"><span>Total</span><span>${{total:0.00}}</span></div>
          <p class="note">Prices are in Australian dollars before GST.</p>
        </main>
      </div>
    </body>
    </html>
    """;
    }

    // Makes text from the file safe to show on a page
    private static string Safe(string text) => WebUtility.HtmlEncode(text);
}