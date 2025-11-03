using QCSupervisor.Application.Interfaces;
using QCSupervisor.Domain.Dtos;
using QCSupervisor.Domain.Entities;

namespace QCSupervisor.Infrastructure.Services;

public class ThresholdDecisionEngine : IDecisionEngine
{
    public Decision Evaluate(InspectionResult result, ArticleConfig config)
    {
        // Simple threshold-based logic for the MVP
        bool isAccepted = !result.HasDefects;

        return new Decision
        {
            FrameId = result.FrameId,
            IsAccepted = isAccepted,
            Reason = isAccepted ? "No defects found." : "Defects detected by processor."
        };
    }
}
