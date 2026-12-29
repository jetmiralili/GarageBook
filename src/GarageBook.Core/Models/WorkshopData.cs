namespace GarageBook.Core.Models;

public class WorkshopSettings
{
    public string WorkshopName { get; set; } = "GarageBook Workshop";
    public decimal VatPercent { get; set; } = 18m;
    public decimal DefaultLaborRate { get; set; } = 900m;
}

/// <summary>Everything the application saves. One object = one JSON file.</summary>
public class WorkshopData
{
    public int LastId { get; set; }
    public WorkshopSettings Settings { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
    public List<Vehicle> Vehicles { get; set; } = new();
    public List<RepairJob> Jobs { get; set; } = new();
    public List<Invoice> Invoices { get; set; } = new();

    public int NextId() => ++LastId;

    public bool IsEmpty => Customers.Count == 0;
}
