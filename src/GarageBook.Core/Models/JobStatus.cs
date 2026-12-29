namespace GarageBook.Core.Models;

public enum JobStatus
{
    Waiting,
    InProgress,
    Ready,
    Delivered
}

public static class JobStatusExtensions
{
    public static string ToText(this JobStatus status) =>
        status == JobStatus.InProgress ? "In progress" : status.ToString();
}
