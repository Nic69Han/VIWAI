using QCSupervisor.Application.Interfaces;
using QCSupervisor.Domain.Dtos;
using QCSupervisor.Domain.Entities;

namespace QCSupervisor.Infrastructure.Services;

public class DummyImageProcessor : IImageProcessor
{
    public Task<InspectionResult> ProcessAsync(ImageFrame frame, ArticleConfig config, CancellationToken ct)
    {
        // Simulate processing time
        // await Task.Delay(20, ct);

        var random = new Random();
        bool hasDefects = random.Next(0, 10) == 0; // 10% chance of defects

        var result = new InspectionResult
        {
            FrameId = frame.FrameId,
            HasDefects = hasDefects,
            ConfidenceScore = hasDefects ? random.NextDouble() * 0.5 + 0.5 : random.NextDouble() * 0.5,
            Defects = hasDefects
                ? new List<DefectInfo>
                  {
                      new DefectInfo
                      {
                          RuleName = "Simulated Defect",
                          Score = 0.95,
                          Box = new BoundingBox(100, 100, 50, 50)
                      }
                  }
                : new List<DefectInfo>()
        };

        return Task.FromResult(result);
    }
}
