namespace QCSupervisor.Application.Dtos;

public record KpiDto
{
    public double InspectionsPerMinute { get; init; }
    public long TotalInspected { get; init; }
    public long TotalAccepted { get; init; }
    public long TotalRejected { get; init; }
    public double RejectionRate { get; init; }
    public DateTime LastUpdated { get; init; } = DateTime.UtcNow;
}
