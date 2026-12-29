namespace GarageBook.Core.Models;

public class InvoiceLine
{
    public string Text { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal Total => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}

/// <summary>
/// An invoice keeps its own copy of names, prices and VAT.
/// Editing a customer or the VAT rate later must not change an old invoice.
/// </summary>
public class Invoice
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public string Number { get; set; } = "";
    public DateTime IssuedOn { get; set; }
    public string CustomerName { get; set; } = "";
    public string VehicleText { get; set; } = "";
    public decimal VatPercent { get; set; }
    public DateTime? PaidOn { get; set; }
    public List<InvoiceLine> Lines { get; set; } = new();

    public decimal Subtotal => Lines.Sum(l => l.Total);
    public decimal VatAmount => Math.Round(Subtotal * VatPercent / 100m, 2, MidpointRounding.AwayFromZero);
    public decimal Total => Subtotal + VatAmount;
    public bool IsPaid => PaidOn.HasValue;
}
