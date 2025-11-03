using QCSupervisor.Domain.Dtos;
using QCSupervisor.Domain.Entities;

namespace QCSupervisor.Application.Interfaces;

/// <summary>
/// Abstraction for making a final accept/reject decision based on inspection results.
/// </summary>
public interface IDecisionEngine
{
    /// <summary>
    /// Evaluates the inspection result against the article's configuration to make a decision.
    /// </summary>
    /// <param name="result">The inspection result from the image processor.</param>
    /// <param name="config">The article configuration.</param>
    /// <returns>The final decision.</returns>
    Decision Evaluate(InspectionResult result, ArticleConfig config);
}
