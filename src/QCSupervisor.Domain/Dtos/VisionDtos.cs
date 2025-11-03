namespace QCSupervisor.Domain.Dtos;

/// <summary>
/// Represents a single frame captured from a camera.
/// </summary>
public record ImageFrame
{
    public Guid FrameId { get; init; } = Guid.NewGuid();
    public string CameraId { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public long FrameNumber { get; init; }
    public byte[] ImageData { get; init; } = Array.Empty<byte>();
    public int Width { get; init; }
    public int Height { get; init; }
}

/// <summary>
/// Contains the output of the IImageProcessor.
/// </summary>
public record InspectionResult
{
    public Guid FrameId { get; init; }
    public bool HasDefects { get; init; }
    public double ConfidenceScore { get; init; }
    public string? ErrorMessage { get; init; }
    public List<DefectInfo> Defects { get; init; } = new();
}

/// <summary>
/// Detailed information about a detected defect.
/// </summary>
public record DefectInfo
{
    public string RuleName { get; init; } = string.Empty;
    public double Score { get; init; }
    public BoundingBox Box { get; init; }
}

/// <summary>
/// Represents a rectangular region in an image.
/// </summary>
public record BoundingBox(int X, int Y, int Width, int Height);

/// <summary>
/// The final decision made by the IDecisionEngine.
/// </summary>
public record Decision
{
    public Guid FrameId { get; init; }
    public bool IsAccepted { get; init; }
    public string Reason { get; init; } = string.Empty;
}
