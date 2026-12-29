using System.Globalization;
using GarageBook.Core;
using GarageBook.Core.Models;
using GarageBook.Core.Services;
using GarageBook.Core.Storage;

// A small test runner without extra packages. Run it with:
//   dotnet run --project tests/GarageBook.Tests

var today = new DateTime(2026, 5, 20, 10, 0, 0);
int passed = 0, failed = 0;

await Test("Customer: all wrong fields are reported together", async () =>
{
    var app = new TestApp(today);
    var error = await ExpectRule(() => app.Customers.SaveAsync(new Customer { FullName = "", Phone = "abc", Email = "x" }));
    Check(error.Fields.Count == 3);
    Check(app.Workshop.Data.Customers.Count == 0);
});

await Test("Customer: add, edit and delete", async () =>
{
    var app = new TestApp(today);
    await app.Customers.SaveAsync(new Customer { FullName = "Ana Test", Phone = "070 123 456" });
    var id = app.Workshop.Data.Customers.Single().Id;
    await app.Customers.SaveAsync(new Customer { Id = id, FullName = "Ana New", Phone = "070 123 456" });
    Check(app.Workshop.Data.Customers.Single().FullName == "Ana New");
    await app.Customers.DeleteAsync(id);
    Check(app.Workshop.Data.Customers.Count == 0);
});

await Test("Customer with a vehicle cannot be deleted", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await ExpectRule(() => app.Customers.DeleteAsync(app.Workshop.Data.Customers[0].Id));
});

await Test("Vehicle: the same plate in another format is refused", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    var error = await ExpectRule(() => app.Vehicles.SaveAsync(new Vehicle
    {
        CustomerId = app.Workshop.Data.Customers[0].Id, Plate = "sk-1234 ab", Make = "Fiat", Model = "Punto", Year = 2010
    }));
    Check(error.Fields.ContainsKey("Plate"));
});

await Test("Job: cannot skip a step", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await ExpectRule(() => app.Jobs.MoveAsync(app.JobId, JobStatus.Ready));
    Check(app.Job.Status == JobStatus.Waiting);
});

await Test("Job: needs an invoice before delivery, then is closed", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await app.MakeReadyAsync();
    await ExpectRule(() => app.Jobs.MoveAsync(app.JobId, JobStatus.Delivered));
    await app.Invoices.IssueAsync(app.JobId);
    await app.Jobs.MoveAsync(app.JobId, JobStatus.Delivered);
    Check(app.Job.DeliveredOn == today);
    await ExpectRule(() => app.Jobs.MoveAsync(app.JobId, JobStatus.Ready));
});

await Test("Job: cannot be edited, deleted or moved back after the invoice", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await app.MakeReadyAsync();
    await app.Invoices.IssueAsync(app.JobId);
    await ExpectRule(() => app.Jobs.SaveAsync(app.Job));
    await ExpectRule(() => app.Jobs.DeleteAsync(app.JobId));
    await ExpectRule(() => app.Jobs.MoveAsync(app.JobId, JobStatus.InProgress));
});

await Test("Job: due today is not overdue, due yesterday is", () =>
{
    var job = new RepairJob { DueOn = today.Date };
    Check(!job.IsOverdue(today));
    Check(job.IsOverdue(today.AddDays(1)));
    job.Status = JobStatus.Ready;
    Check(!job.IsOverdue(today.AddDays(1)));
    return Task.CompletedTask;
});

await Test("Invoice: totals are correct (2 h x 900 + 3 x 500, VAT 18%)", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await app.MakeReadyAsync();
    await app.Invoices.IssueAsync(app.JobId);
    var invoice = app.Workshop.Data.Invoices.Single();
    Check(invoice.Number == "2026-001");
    Check(invoice.Subtotal == 3300m);
    Check(invoice.VatAmount == 594m);
    Check(invoice.Total == 3894m);
});

await Test("Invoice: later changes to VAT and names do not change it", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await app.MakeReadyAsync();
    await app.Invoices.IssueAsync(app.JobId);
    await app.Settings.SaveAsync(new WorkshopSettings { WorkshopName = "X", VatPercent = 5, DefaultLaborRate = 1 });
    var customer = app.Workshop.Data.Customers[0];
    await app.Customers.SaveAsync(new Customer { Id = customer.Id, FullName = "Other Name", Phone = "070123456" });
    var invoice = app.Workshop.Data.Invoices.Single();
    Check(invoice.Total == 3894m && invoice.CustomerName == "Test Owner");
});

await Test("Invoice: paid cannot be cancelled, unpaid can", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await app.MakeReadyAsync();
    await app.Invoices.IssueAsync(app.JobId);
    var id = app.Workshop.Data.Invoices.Single().Id;
    await app.Invoices.SetPaidAsync(id, true);
    await ExpectRule(() => app.Invoices.CancelAsync(id));
    await app.Invoices.SetPaidAsync(id, false);
    await app.Invoices.CancelAsync(id);
    Check(app.Workshop.Data.Invoices.Count == 0);
});

await Test("Search: every word must match, in any field", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    Check(app.Jobs.Search(new JobFilter { Text = "owner brake" }).Count == 1);
    Check(app.Jobs.Search(new JobFilter { Text = "SK1234" }).Count == 1);
    Check(app.Jobs.Search(new JobFilter { Text = "owner clutch" }).Count == 0);
    Check(app.Jobs.Search(new JobFilter { Status = JobStatus.Ready }).Count == 0);
});

await Test("Service reminder: due after exactly 12 months, not when in the workshop", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    var vehicle = app.Workshop.Data.Vehicles[0];
    Check(!app.Vehicles.IsServiceDue(vehicle));
    app.Job.Status = JobStatus.Delivered;
    app.Job.DeliveredOn = today.AddMonths(-12);
    Check(app.Vehicles.IsServiceDue(vehicle));
    app.Job.DeliveredOn = today.AddMonths(-12).AddDays(1);
    Check(!app.Vehicles.IsServiceDue(vehicle));
});

await Test("Report: months without invoices appear as 0", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    await app.MakeReadyAsync();
    await app.Invoices.IssueAsync(app.JobId);
    var points = app.Reports.LastSixMonths();
    Check(points.Count == 6);
    Check(points.Take(5).All(p => p.Value == 0));
    Check(points[5].Value == 3894m);
    await ExpectRule(() => { app.Reports.Create(ReportKind.PartsUsed, today, today.AddDays(-1)); return Task.CompletedTask; });
});

await Test("CSV: separators and quotes inside text are escaped", () =>
{
    var report = new ReportTable("T", "Name", "Value");
    report.Rows.Add(new object[] { "A, \"B\"", 1.5m });
    string csv = CsvWriter.ToCsv(report, CultureInfo.InvariantCulture);
    Check(csv.Contains("\"A, \"\"B\"\"\",1.5"));
    return Task.CompletedTask;
});

await Test("Invoice page: special characters are encoded", () =>
{
    var html = InvoiceHtml.Create(new Invoice { CustomerName = "<b>A</b>" }, "Shop & Co");
    Check(html.Contains("&lt;b&gt;A") && html.Contains("Shop &amp; Co"));
    return Task.CompletedTask;
});

await Test("A failed save keeps the old data", async () =>
{
    var app = await TestApp.WithJobAsync(today);
    app.Store.Fail = true;
    try { await app.Jobs.DeleteAsync(app.JobId); Check(false); }
    catch (IOException) { }
    Check(app.Workshop.Data.Jobs.Count == 1);
    Check(!app.Workshop.IsSaving);
});

await Test("File: save and load return the same data", () => WithFolder(async folder =>
{
    var store = new JsonDataStore(Path.Combine(folder, "data.json"));
    var sample = SampleData.Create(today);
    await store.SaveAsync(sample);
    var loaded = await store.LoadAsync();
    Check(loaded.Warning == null);
    Check(WorkshopJson.ToJson(loaded.Data) == WorkshopJson.ToJson(sample));
}));

await Test("File: a damaged file is kept and the backup is loaded", () => WithFolder(async folder =>
{
    string path = Path.Combine(folder, "data.json");
    var store = new JsonDataStore(path);
    await store.SaveAsync(SampleData.Create(today));
    await store.SaveAsync(SampleData.Create(today));
    File.WriteAllText(path, "{ broken");
    var loaded = await store.LoadAsync();
    Check(loaded.Warning != null && loaded.Data.Customers.Count == 5);
    Check(Directory.GetFiles(folder, "*.damaged-*").Length == 1);
}));

await Test("Import: a bad file is refused and changes nothing", () => WithFolder(async folder =>
{
    var app = await TestApp.WithJobAsync(today);
    string path = Path.Combine(folder, "import.json");
    foreach (string bad in new[] { "hello", "null", "{\"Customers\":null}", "{\"Vehicles\":[{\"Id\":1,\"CustomerId\":99,\"Plate\":\"A\"}]}" })
    {
        File.WriteAllText(path, bad);
        await ExpectRule(() => app.Settings.ImportAsync(path));
    }
    Check(app.Workshop.Data.Jobs.Count == 1);
}));

await Test("Export and import: the backup restores everything", () => WithFolder(async folder =>
{
    var app = await TestApp.WithJobAsync(today);
    string path = Path.Combine(folder, "backup.json");
    string before = WorkshopJson.ToJson(app.Workshop.Data);
    await app.Settings.ExportAsync(path);
    await app.Jobs.DeleteAsync(app.JobId);
    await app.Settings.ImportAsync(path);
    Check(WorkshopJson.ToJson(app.Workshop.Data) == before);
}));

Console.WriteLine();
Console.WriteLine($"{passed} passed, {failed} failed");
return failed == 0 ? 0 : 1;

async Task Test(string name, Func<Task> body)
{
    try
    {
        await body();
        passed++;
        Console.WriteLine("PASS  " + name);
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL  {name}: {ex.Message}");
    }
}

static void Check(bool condition, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(condition))] string text = "")
{
    if (!condition)
        throw new InvalidOperationException("Expected: " + text);
}

static async Task<RuleException> ExpectRule(Func<Task> action)
{
    try
    {
        await action();
    }
    catch (RuleException ex)
    {
        return ex;
    }
    throw new InvalidOperationException("Expected a rule error, but the action succeeded.");
}

static async Task WithFolder(Func<string, Task> body)
{
    string folder = Path.Combine(Path.GetTempPath(), "garagebook-" + Guid.NewGuid());
    Directory.CreateDirectory(folder);
    try { await body(folder); }
    finally { Directory.Delete(folder, true); }
}
