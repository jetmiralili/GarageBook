using GarageBook.Core.Services;

namespace GarageBook.App;

/// <summary>Creates the services once and gives the same ones to every page.</summary>
public class AppServices
{
    public Workshop Workshop { get; }
    public string DataFile { get; }
    public CustomerService Customers { get; }
    public VehicleService Vehicles { get; }
    public JobService Jobs { get; }
    public InvoiceService Invoices { get; }
    public ReportService Reports { get; }
    public SettingsService Settings { get; }

    public AppServices(Workshop workshop, string dataFile)
    {
        Workshop = workshop;
        DataFile = dataFile;
        Customers = new CustomerService(workshop);
        Vehicles = new VehicleService(workshop);
        Jobs = new JobService(workshop);
        Invoices = new InvoiceService(workshop);
        Reports = new ReportService(workshop);
        Settings = new SettingsService(workshop);
    }
}
