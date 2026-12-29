namespace GarageBook.App.Helpers;

// These small classes hold exactly what the tables show.
// The real entities stay in GarageBook.Core.

public interface IRow
{
    int Id { get; }
}

public class CustomerRow : IRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public int Vehicles { get; set; }
    public string Notes { get; set; } = "";
}

public class VehicleRow : IRow
{
    public int Id { get; set; }
    public string Plate { get; set; } = "";
    public string Car { get; set; } = "";
    public int Year { get; set; }
    public string Owner { get; set; } = "";
    public int Mileage { get; set; }
    public DateTime? LastService { get; set; }
    public string Service { get; set; } = "";
}

public class JobRow : IRow
{
    public int Id { get; set; }
    public string Plate { get; set; } = "";
    public string Car { get; set; } = "";
    public string Work { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime Due { get; set; }
    public decimal Total { get; set; }
    public string Invoice { get; set; } = "";
    public bool IsOverdue { get; set; }
}

public class InvoiceRow : IRow
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public DateTime Date { get; set; }
    public string Customer { get; set; } = "";
    public string Vehicle { get; set; } = "";
    public decimal Total { get; set; }
    public string Status { get; set; } = "";
}
