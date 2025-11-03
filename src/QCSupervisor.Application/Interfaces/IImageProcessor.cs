using QCSupervisor.Domain.Dtos;
using QCSupervisor.Domain.Entities;

namespace QCSupervisor.Application.Interfaces;

/// <summary>
/// Abstraction for processing an image frame to find defects.
/// </summary>
public interface IImageProcessor
{
    /// <summary>
    /// Processes a single image frame against a given article configuration.
    /// </summary>
    /// <param name="frame">The image frame to process.</param>
    /// <param name="config">The article configuration containing inspection rules.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The result of the inspection.</returns>
    Task<InspectionResult> ProcessAsync(ImageFrame frame, ArticleConfig config, CancellationToken ct);
}
