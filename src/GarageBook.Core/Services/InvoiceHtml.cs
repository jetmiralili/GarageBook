using System.Net;
using System.Text;
using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

/// <summary>Creates a printable web page for one invoice.</summary>
public static class InvoiceHtml
{
    public static string Create(Invoice invoice, string workshopName)
    {
        var rows = new StringBuilder();
        foreach (var line in invoice.Lines)
            rows.AppendLine($"<tr><td>{Encode(line.Text)}</td><td>{line.Quantity:0.##}</td><td>{line.UnitPrice:N2}</td><td>{line.Total:N2}</td></tr>");

        string paid = invoice.IsPaid ? $"Paid on {invoice.PaidOn:dd.MM.yyyy}" : "Not paid";
        return $@"<!DOCTYPE html>
<html lang=""en"">
<head>
<meta charset=""utf-8"">
<title>Invoice {Encode(invoice.Number)}</title>
<style>
body {{ font-family: 'Segoe UI', sans-serif; max-width: 720px; margin: 40px auto; color: #1f2a33; }}
table {{ width: 100%; border-collapse: collapse; margin: 24px 0; }}
th, td {{ padding: 8px; border-bottom: 1px solid #ccd3d9; text-align: right; }}
th:first-child, td:first-child {{ text-align: left; }}
.total {{ font-size: 1.3em; font-weight: 600; }}
</style>
</head>
<body>
<h1>{Encode(workshopName)}</h1>
<p>Invoice <strong>{Encode(invoice.Number)}</strong>, {invoice.IssuedOn:dd.MM.yyyy}<br>
Customer: {Encode(invoice.CustomerName)}<br>
Vehicle: {Encode(invoice.VehicleText)}</p>
<table>
<tr><th>Item</th><th>Quantity</th><th>Price</th><th>Total</th></tr>
{rows}</table>
<p>Subtotal: {invoice.Subtotal:N2} MKD<br>
VAT {invoice.VatPercent:0.##}%: {invoice.VatAmount:N2} MKD</p>
<p class=""total"">Total: {invoice.Total:N2} MKD</p>
<p>{paid}</p>
</body>
</html>";
    }

    public static async Task WriteAsync(Invoice invoice, string workshopName, string path)
    {
        using var writer = new StreamWriter(path, false, new UTF8Encoding(false));
        await writer.WriteAsync(Create(invoice, workshopName));
    }

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
