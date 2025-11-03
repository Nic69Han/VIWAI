using QCSupervisor.Domain.Dtos;

namespace QCSupervisor.Application.Interfaces;

/// <summary>
/// Abstraction for acquiring images from a source (e.g., camera).
/// </summary>
public interface IImageAcquisition
{
    /// <summary>
    /// Event fired whenever a new frame is received.
    /// </summary>
    event Func<ImageFrame, Task> FrameReceived;

    /// <summary>
    /// Starts the image acquisition process.
    /// </summary>
    Task StartAsync(CancellationToken ct);

    /// <summary>
    /// Stops the image acquisition process.
    /// </summary>
    Task StopAsync();
}
