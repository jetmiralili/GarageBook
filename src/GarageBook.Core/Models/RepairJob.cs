namespace GarageBook.Core.Models;

public class RepairJob
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string Description { get; set; } = "";
    public JobStatus Status { get; set; } = JobStatus.Waiting;
    public DateTime CreatedOn { get; set; }
    public DateTime DueOn { get; set; }
    public DateTime? DeliveredOn { get; set; }
    public decimal LaborHours { get; set; }
    public decimal LaborRate { get; set; }
    public List<JobPart> Parts { get; set; } = new();

    public decimal LaborTotal => Math.Round(LaborHours * LaborRate, 2, MidpointRounding.AwayFromZero);
    public decimal PartsTotal => Parts.Sum(p => p.Total);
    public decimal Subtotal => LaborTotal + PartsTotal;

    public bool IsOpen => Status != JobStatus.Delivered;

    /// <summary>A job is late only while work remains. A finished car waiting for pickup is not late.</summary>
    public bool IsOverdue(DateTime today) =>
        (Status == JobStatus.Waiting || Status == JobStatus.InProgress) && DueOn.Date < today.Date;

    /// <summary>A job moves one step at a time. A delivered job is closed for good.</summary>
    public bool CanMoveTo(JobStatus next) =>
        Status != JobStatus.Delivered && Math.Abs((int)next - (int)Status) == 1;
}
