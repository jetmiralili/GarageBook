using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

public class InvoiceService
{
    private readonly Workshop _workshop;
    private readonly Func<DateTime> _now;

    public InvoiceService(Workshop workshop, Func<DateTime>? now = null)
    {
        _workshop = workshop;
        _now = now ?? (() => DateTime.Now);
    }

    public List<Invoice> Search(string text = "", bool onlyUnpaid = false)
    {
        return _workshop.Data.Invoices
            .Where(i => !onlyUnpaid || !i.IsPaid)
            .Where(i => TextSearch.Matches(text, i.Number, i.CustomerName, i.VehicleText))
            .OrderByDescending(i => i.IssuedOn)
            .ThenByDescending(i => i.Id)
            .ToList();
    }

    public Invoice? Find(int id) => _workshop.Data.Invoices.FirstOrDefault(i => i.Id == id);

    public Task IssueAsync(int jobId)
    {
        return _workshop.ChangeAsync(data =>
        {
            var job = data.Jobs.FirstOrDefault(j => j.Id == jobId)
                ?? throw new RuleException("This job no longer exists.");
            if (data.Invoices.Any(i => i.JobId == jobId))
                throw new RuleException("This job already has an invoice.");
            if (job.Status != JobStatus.Ready)
                throw new RuleException("Only a job with status Ready can be invoiced.");
            if (job.Subtotal <= 0)
                throw new RuleException("Add labor hours or parts before you issue the invoice.");

            data.Invoices.Add(CreateInvoice(data, job, _now()));
        });
    }

    public Task SetPaidAsync(int id, bool isPaid)
    {
        return _workshop.ChangeAsync(data =>
        {
            var invoice = data.Invoices.FirstOrDefault(i => i.Id == id)
                ?? throw new RuleException("This invoice no longer exists.");
            invoice.PaidOn = isPaid ? _now() : null;
        });
    }

    public Task CancelAsync(int id)
    {
        return _workshop.ChangeAsync(data =>
        {
            var invoice = data.Invoices.FirstOrDefault(i => i.Id == id)
                ?? throw new RuleException("This invoice no longer exists.");
            if (invoice.IsPaid)
                throw new RuleException("A paid invoice cannot be cancelled.");
            if (data.Jobs.Any(j => j.Id == invoice.JobId && j.Status == JobStatus.Delivered))
                throw new RuleException("The car is already delivered, so this invoice must stay.");
            data.Invoices.Remove(invoice);
        });
    }

    internal static Invoice CreateInvoice(WorkshopData data, RepairJob job, DateTime issuedOn)
    {
        var vehicle = data.Vehicles.First(v => v.Id == job.VehicleId);
        var customer = data.Customers.First(c => c.Id == vehicle.CustomerId);

        var invoice = new Invoice
        {
            Id = data.NextId(),
            JobId = job.Id,
            Number = NextNumber(data, issuedOn.Year),
            IssuedOn = issuedOn,
            CustomerName = customer.FullName,
            VehicleText = vehicle.DisplayName,
            VatPercent = data.Settings.VatPercent
        };

        if (job.LaborTotal > 0)
            invoice.Lines.Add(new InvoiceLine { Text = "Labor: " + job.Description, Quantity = job.LaborHours, UnitPrice = job.LaborRate });
        invoice.Lines.AddRange(job.Parts.Select(p =>
            new InvoiceLine { Text = p.Name, Quantity = p.Quantity, UnitPrice = p.UnitPrice }));
        return invoice;
    }

    /// <summary>Numbers look like 2026-001 and start again every year.</summary>
    private static string NextNumber(WorkshopData data, int year)
    {
        string prefix = year + "-";
        int last = data.Invoices
            .Where(i => i.Number.StartsWith(prefix, StringComparison.Ordinal))
            .Select(i => int.TryParse(i.Number.Substring(prefix.Length), out int n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return prefix + (last + 1).ToString("000");
    }
}
