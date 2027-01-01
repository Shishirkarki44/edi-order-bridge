using EdiOrders.Core;
using System.Text.Json;
using Xunit.Sdk;

namespace EdiOrders.Tests;

public class OrderReaderTests
{
  private const string EdiOrder =
    "BGM+220+PO10001+9'" +
    "DTM+137:20261223:102'" +
    "NAD+BY+BUYER01::92'" +
    "NAD+SU+SUPPLIER01::92'" +
    "LIN+1++ITEM-A:SA'QTY+21:10'PRI+AAA:12.50'" +
    "LIN+2++ITEM-B:SA'QTY+21:5'PRI+AAA:8.00'" +
    "CNT+2:2'";

  [Fact]
  public void All_formats_give_the_same_order()
  {
    // Turn each order into text so they can be compared
    var edi = JsonSerializer.Serialize(new EdifactOrderReader().Read(EdiOrder));
    var json = JsonSerializer.Serialize(new JsonOrderReader().Read(JsonOrder));
    var xml = JsonSerializer.Serialize(new XmlOrderReader().Read(XmlOrder));

    Assert.Equal(edi, json);
    Assert.Equal(edi, xml);
  }

  private const string JsonOrder = """
        {
          "number": "PO10001",
          "date": "2026-12-23",
          "buyer": "BUYER01",
          "supplier": "SUPPLIER01",
          "lines": [
            { "number": 1, "itemCode": "ITEM-A", "quantity": 10, "price": 12.50 },
            { "number": 2, "itemCode": "ITEM-B", "quantity": 5, "price": 8.00 }
          ]
        }
        """;
  [Fact]
  public void Json_file_gives_correct_order()
  {
    var order = new JsonOrderReader().Read(JsonOrder);

    Assert.Equal("PO10001", order.Number);
    Assert.Equal(165.00m, order.Lines.Sum(l => l.Quantity * l.Price));
  }
  [Fact]
  public void Json_missing_number_gives_clear_error()
  {
    // Break the file
    var text = JsonOrder.Replace("PO10001", "");
    // Expect the error
    var error = Assert.Throws<FormatException>(
        () => new JsonOrderReader().Read(text));

    // Check the message
    Assert.Equal("Order number is missing", error.Message);
  }

  [Fact]
  public void Json_missing_buyer_gives_clear_error()
  {
    // Break the file
    var text = JsonOrder.Replace("BUYER01", "");
    // Expect the error
    var error = Assert.Throws<FormatException>(
        () => new JsonOrderReader().Read(text));
    // Check the message
    Assert.Equal("Buyer is missing", error.Message);
  }

  private const string XmlOrder = """
    <Order>
      <Number>PO10001</Number>
      <Date>2026-12-23</Date>
      <Buyer>BUYER01</Buyer>
      <Supplier>SUPPLIER01</Supplier>
      <Lines>
        <Line number="1">
          <ItemCode>ITEM-A</ItemCode>
          <Quantity>10</Quantity>
          <Price>12.50</Price>
        </Line>
        <Line number="2">
          <ItemCode>ITEM-B</ItemCode>
          <Quantity>5</Quantity>
          <Price>8.00</Price>
        </Line>
      </Lines>
    </Order>
    """;

  [Fact]
  public void Xml_file_gives_correct_order()
  {
    var order = new XmlOrderReader().Read(XmlOrder);

    Assert.Equal("PO10001", order.Number);
    Assert.Equal("BUYER01", order.Buyer);
    Assert.Equal("SUPPLIER01", order.Supplier);
    Assert.Equal(165.00m, order.Lines.Sum(l => l.Quantity * l.Price));
  }

  [Theory]
  [InlineData("")]                    // Tag is missing
  [InlineData("<Number></Number>")]   // Tag is empty
  [InlineData("<Number>  </Number>")] // Only spaces
  public void Xml_missing_number_gives_clear_error(string badNumber)
  {
    // Break the file
    var text = XmlOrder.Replace("<Number>PO10001</Number>", badNumber);

    // Expect the error
    var error = Assert.Throws<FormatException>(
        () => new XmlOrderReader().Read(text));

    // Check the message
    Assert.Equal("Number is missing", error.Message);
  }
  [Fact]
  public void Xml_missing_buyer_gives_clear_error()
  {
    // Break the file
    var text = XmlOrder.Replace("<Buyer>BUYER01</Buyer>", "");

    // Expect the error
    var error = Assert.Throws<FormatException>(
        () => new XmlOrderReader().Read(text));

    // Check the message
    Assert.Equal("Buyer is missing", error.Message);
  }

}