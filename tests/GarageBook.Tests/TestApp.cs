using GarageBook.Core.Models;
using GarageBook.Core.Services;
using GarageBook.Core.Storage;

/// <summary>Keeps data in memory, so the rules can be tested without files.</summary>
class MemoryStore : IDataStore
{
    public bool Fail { get; set; }

    public Task<LoadResult> LoadAsync() => Task.FromResult(new LoadResult(new WorkshopData()));

    public Task SaveAsync(WorkshopData data) =>
        Fail ? Task.FromException(new IOException("Disk full")) : Task.CompletedTask;
}

class TestApp
{
    public MemoryStore Store { get; } = new();
    public Workshop Workshop { get; }
    public CustomerService Customers { get; }
    public VehicleService Vehicles { get; }
    public JobService Jobs { get; }
    public InvoiceService Invoices { get; }
    public ReportService Reports { get; }
    public SettingsService Settings { get; }

    public TestApp(DateTime today)
    {
        Workshop = new Workshop(Store);
        Customers = new CustomerService(Workshop);
        Vehicles = new VehicleService(Workshop, () => today);
        Jobs = new JobService(Workshop, () => today);
        Invoices = new InvoiceService(Workshop, () => today);
        Reports = new ReportService(Workshop, () => today);
        Settings = new SettingsService(Workshop);
    }

    public RepairJob Job => Workshop.Data.Jobs[0];
    public int JobId => Job.Id;

    public static async Task<TestApp> WithJobAsync(DateTime today)
    {
        var app = new TestApp(today);
        await app.Customers.SaveAsync(new Customer { FullName = "Test Owner", Phone = "070123456" });
        await app.Vehicles.SaveAsync(new Vehicle
        {
            CustomerId = app.Workshop.Data.Customers[0].Id, Plate = "SK 1234 AB", Make = "Opel", Model = "Corsa", Year = 2015
        });
        await app.Jobs.SaveAsync(new RepairJob
        {
            VehicleId = app.Workshop.Data.Vehicles[0].Id, Description = "Brake pads", DueOn = today.AddDays(2),
            LaborHours = 2, LaborRate = 900,
            Parts = { new JobPart { Name = "Brake pad", Quantity = 3, UnitPrice = 500 } }
        });
        return app;
    }

    public async Task MakeReadyAsync()
    {
        await Jobs.MoveAsync(JobId, JobStatus.InProgress);
        await Jobs.MoveAsync(JobId, JobStatus.Ready);
    }
}
