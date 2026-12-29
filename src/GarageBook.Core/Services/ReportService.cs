using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

public enum ReportKind
{
    RevenueByMonth,
    RevenueByCustomer,
    PartsUsed,
    JobsByMake
}

public class ChartPoint
{
    public string Label { get; }
    public decimal Value { get; }

    public ChartPoint(string label, decimal value)
    {
        Label = label;
        Value = value;
    }
}

/// <summary>One report. The grid, the chart and the CSV export all read this same object.</summary>
public class ReportTable
{
    public string Title { get; }
    public string[] Columns { get; }
    public List<object[]> Rows { get; } = new();
    public List<ChartPoint> Chart { get; } = new();

    public ReportTable(string title, params string[] columns)
    {
        Title = title;
        Columns = columns;
    }
}

public class DashboardSummary
{
    public int OpenJobs { get; set; }
    public int OverdueJobs { get; set; }
    public decimal UnpaidTotal { get; set; }
    public decimal InvoicedThisMonth { get; set; }
}

public class ReportService
{
    private readonly Workshop _workshop;
    private readonly Func<DateTime> _now;

    public ReportService(Workshop workshop, Func<DateTime>? now = null)
    {
        _workshop = workshop;
        _now = now ?? (() => DateTime.Now);
    }

    public DashboardSummary GetSummary()
    {
        var today = _now();
        var data = _workshop.Data;
        return new DashboardSummary
        {
            OpenJobs = data.Jobs.Count(j => j.IsOpen),
            OverdueJobs = data.Jobs.Count(j => j.IsOverdue(today)),
            UnpaidTotal = data.Invoices.Where(i => !i.IsPaid).Sum(i => i.Total),
            InvoicedThisMonth = data.Invoices
                .Where(i => i.IssuedOn.Year == today.Year && i.IssuedOn.Month == today.Month)
                .Sum(i => i.Total)
        };
    }

    public List<ChartPoint> LastSixMonths()
    {
        var firstDay = new DateTime(_now().Year, _now().Month, 1).AddMonths(-5);
        return Create(ReportKind.RevenueByMonth, firstDay, _now()).Chart;
    }

    /// <summary>Both dates are included.</summary>
    public ReportTable Create(ReportKind kind, DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            throw new RuleException("The start date must be before the end date.");

        var invoices = _workshop.Data.Invoices
            .Where(i => i.IssuedOn.Date >= from.Date && i.IssuedOn.Date <= to.Date)
            .ToList();
        var jobs = _workshop.Data.Jobs
            .Where(j => j.CreatedOn.Date >= from.Date && j.CreatedOn.Date <= to.Date)
            .ToList();

        return kind switch
        {
            ReportKind.RevenueByMonth => RevenueByMonth(invoices, from, to),
            ReportKind.RevenueByCustomer => RevenueByCustomer(invoices),
            ReportKind.PartsUsed => PartsUsed(jobs),
            _ => JobsByMake(jobs)
        };
    }

    private static ReportTable RevenueByMonth(List<Invoice> invoices, DateTime from, DateTime to)
    {
        var report = new ReportTable("Invoiced by month (with VAT)", "Month", "Invoices", "Invoiced", "Paid");
        // Walk over the calendar, so a month without invoices still appears as 0.
        for (var month = new DateTime(from.Year, from.Month, 1); month <= to; month = month.AddMonths(1))
        {
            var group = invoices.Where(i => i.IssuedOn.Year == month.Year && i.IssuedOn.Month == month.Month).ToList();
            AddRevenueRow(report, month.ToString("yyyy-MM"), month.ToString("MMM yyyy"), group);
        }
        return report;
    }

    private ReportTable RevenueByCustomer(List<Invoice> invoices)
    {
        var report = new ReportTable("Invoiced by customer (with VAT)", "Customer", "Invoices", "Invoiced", "Paid");
        // Group by customer ID, because two customers can have the same name.
        var groups = invoices.GroupBy(CustomerIdOf).OrderByDescending(g => g.Sum(i => i.Total));
        foreach (var group in groups)
        {
            string name = group.OrderByDescending(i => i.IssuedOn).First().CustomerName;
            AddRevenueRow(report, name, name, group.ToList());
        }
        return report;
    }

    private int CustomerIdOf(Invoice invoice)
    {
        var job = _workshop.Data.Jobs.First(j => j.Id == invoice.JobId);
        return _workshop.Data.Vehicles.First(v => v.Id == job.VehicleId).CustomerId;
    }

    private static void AddRevenueRow(ReportTable report, string label, string chartLabel, List<Invoice> invoices)
    {
        decimal total = invoices.Sum(i => i.Total);
        decimal paid = invoices.Where(i => i.IsPaid).Sum(i => i.Total);
        report.Rows.Add(new object[] { label, invoices.Count, total, paid });
        report.Chart.Add(new ChartPoint(chartLabel, total));
    }

    private static ReportTable PartsUsed(List<RepairJob> jobs)
    {
        var report = new ReportTable("Parts used", "Part", "Quantity", "Value without VAT");
        var groups = jobs.SelectMany(j => j.Parts)
            .GroupBy(p => p.Name, StringComparer.CurrentCultureIgnoreCase)
            .OrderByDescending(g => g.Sum(p => p.Quantity));
        foreach (var group in groups)
        {
            int quantity = group.Sum(p => p.Quantity);
            report.Rows.Add(new object[] { group.Key, quantity, group.Sum(p => p.Total) });
            report.Chart.Add(new ChartPoint(group.Key, quantity));
        }
        return report;
    }

    private ReportTable JobsByMake(List<RepairJob> jobs)
    {
        var report = new ReportTable("Jobs by car make", "Make", "Jobs", "Average days to delivery");
        var groups = jobs
            .GroupBy(j => _workshop.Data.Vehicles.First(v => v.Id == j.VehicleId).Make, StringComparer.CurrentCultureIgnoreCase)
            .OrderByDescending(g => g.Count());
        foreach (var group in groups)
        {
            var days = group.Where(j => j.DeliveredOn.HasValue)
                .Select(j => (j.DeliveredOn!.Value.Date - j.CreatedOn.Date).TotalDays)
                .ToList();
            string average = days.Count == 0 ? "-" : days.Average().ToString("0.0");
            report.Rows.Add(new object[] { group.Key, group.Count(), average });
            report.Chart.Add(new ChartPoint(group.Key, group.Count()));
        }
        return report;
    }
}
