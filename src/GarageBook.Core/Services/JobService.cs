using GarageBook.Core.Models;

namespace GarageBook.Core.Services;

public class JobFilter
{
    public string Text { get; set; } = "";
    public JobStatus? Status { get; set; }
    public bool OnlyOverdue { get; set; }
}

public class JobService
{
    private readonly Workshop _workshop;
    private readonly Func<DateTime> _now;

    public JobService(Workshop workshop, Func<DateTime>? now = null)
    {
        _workshop = workshop;
        _now = now ?? (() => DateTime.Now);
    }

    public List<RepairJob> Search(JobFilter filter)
    {
        var today = _now();
        return _workshop.Data.Jobs
            .Where(j => filter.Status == null || j.Status == filter.Status)
            .Where(j => !filter.OnlyOverdue || j.IsOverdue(today))
            .Where(j => MatchesText(j, filter.Text))
            .OrderByDescending(j => j.IsOpen)
            .ThenBy(j => j.DueOn)
            .ToList();
    }

    public RepairJob? Find(int id) => _workshop.Data.Jobs.FirstOrDefault(j => j.Id == id);

    public Vehicle? VehicleOf(RepairJob job) => _workshop.Data.Vehicles.FirstOrDefault(v => v.Id == job.VehicleId);

    public bool HasInvoice(int jobId) => _workshop.Data.Invoices.Any(i => i.JobId == jobId);

    public Task SaveAsync(RepairJob input)
    {
        Validate(input);

        return _workshop.ChangeAsync(data =>
        {
            if (data.Vehicles.All(v => v.Id != input.VehicleId))
                throw new RuleException("This vehicle no longer exists.");

            var job = data.Jobs.FirstOrDefault(j => j.Id == input.Id);
            if (job == null)
            {
                if (input.Id != 0)
                    throw new RuleException("This job no longer exists.");
                job = new RepairJob { Id = data.NextId(), CreatedOn = _now() };
                data.Jobs.Add(job);
            }
            else
            {
                EnsureNoInvoice(data, job.Id);
            }

            job.VehicleId = input.VehicleId;
            job.Description = input.Description.Trim();
            job.DueOn = input.DueOn.Date;
            job.LaborHours = input.LaborHours;
            job.LaborRate = input.LaborRate;
            job.Parts = input.Parts
                .Select(p => new JobPart { Name = p.Name.Trim(), Quantity = p.Quantity, UnitPrice = p.UnitPrice })
                .ToList();
        });
    }

    public Task MoveAsync(int id, JobStatus next)
    {
        return _workshop.ChangeAsync(data =>
        {
            var job = data.Jobs.FirstOrDefault(j => j.Id == id)
                ?? throw new RuleException("This job no longer exists.");

            if (job.Status == JobStatus.Delivered)
                throw new RuleException("This job is delivered and closed. Create a new job for new work.");
            if (!job.CanMoveTo(next))
                throw new RuleException("A job moves one step at a time: Waiting, In progress, Ready, Delivered.");

            if (next == JobStatus.Delivered)
            {
                if (data.Invoices.All(i => i.JobId != id))
                    throw new RuleException("Issue the invoice before you deliver the car (Jobs page, Issue invoice).");
                job.DeliveredOn = _now();
            }
            else
            {
                EnsureNoInvoice(data, id);
            }

            job.Status = next;
        });
    }

    public Task DeleteAsync(int id)
    {
        return _workshop.ChangeAsync(data =>
        {
            EnsureNoInvoice(data, id);
            data.Jobs.RemoveAll(j => j.Id == id);
        });
    }

    private static void EnsureNoInvoice(WorkshopData data, int jobId)
    {
        if (data.Invoices.Any(i => i.JobId == jobId))
            throw new RuleException("This job has an invoice, so it cannot be changed. Cancel the invoice first.");
    }

    private bool MatchesText(RepairJob job, string text)
    {
        var vehicle = VehicleOf(job);
        var owner = _workshop.Data.Customers.FirstOrDefault(c => c.Id == vehicle?.CustomerId);
        return TextSearch.Matches(text, job.Description, vehicle?.DisplayName ?? "",
            Vehicle.NormalizePlate(vehicle?.Plate ?? ""), owner?.FullName ?? "");
    }

    private void Validate(RepairJob input)
    {
        var firstAllowedDay = input.Id == 0 ? _now().Date : (Find(input.Id)?.CreatedOn.Date ?? _now().Date);

        var checker = new FieldChecker();
        checker.Check(input.VehicleId > 0, nameof(RepairJob.VehicleId), "Choose the vehicle.");
        checker.Check(input.Description.Trim().Length >= 3, nameof(RepairJob.Description), "Describe the work.");
        checker.Check(input.DueOn.Date >= firstAllowedDay, nameof(RepairJob.DueOn),
            "The due date cannot be before the day the job was created.");
        checker.Check(input.LaborHours >= 0 && input.LaborRate >= 0, nameof(RepairJob.LaborHours),
            "Hours and hourly rate cannot be negative.");
        checker.Check(input.Parts.All(p => p.Name.Trim() != "" && p.Quantity > 0 && p.UnitPrice >= 0),
            nameof(RepairJob.Parts), "Every part needs a name, a quantity above 0 and a price.");
        checker.ThrowIfAny();
    }
}
