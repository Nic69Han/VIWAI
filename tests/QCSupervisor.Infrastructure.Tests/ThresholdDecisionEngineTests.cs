using QCSupervisor.Domain.Dtos;
using QCSupervisor.Domain.Entities;
using QCSupervisor.Infrastructure.Services;

namespace QCSupervisor.Infrastructure.Tests;

public class ThresholdDecisionEngineTests
{
    private readonly ThresholdDecisionEngine _sut; // System Under Test
    private readonly ArticleConfig _dummyConfig;

    public ThresholdDecisionEngineTests()
    {
        _sut = new ThresholdDecisionEngine();
        _dummyConfig = new ArticleConfig { Name = "TestArticle" };
    }

    [Fact]
    public void Evaluate_ResultWithNoDefects_ReturnsAcceptedDecision()
    {
        // Arrange
        var inspectionResult = new InspectionResult
        {
            FrameId = Guid.NewGuid(),
            HasDefects = false
        };

        // Act
        var decision = _sut.Evaluate(inspectionResult, _dummyConfig);

        // Assert
        Assert.True(decision.IsAccepted);
        Assert.Equal("No defects found.", decision.Reason);
        Assert.Equal(inspectionResult.FrameId, decision.FrameId);
    }

    [Fact]
    public void Evaluate_ResultWithDefects_ReturnsRejectedDecision()
    {
        // Arrange
        var inspectionResult = new InspectionResult
        {
            FrameId = Guid.NewGuid(),
            HasDefects = true,
            Defects = new List<DefectInfo> { new() }
        };

        // Act
        var decision = _sut.Evaluate(inspectionResult, _dummyConfig);

        // Assert
        Assert.False(decision.IsAccepted);
        Assert.Equal("Defects detected by processor.", decision.Reason);
    }
}
