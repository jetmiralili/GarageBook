namespace GarageBook.Core.Models;

public class JobPart
{
    public string Name { get; set; } = "";
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }

    public decimal Total => Quantity * UnitPrice;
}
