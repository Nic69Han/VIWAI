using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using QCSupervisor.Api.Hubs;
using QCSupervisor.Application.Dtos;
using QCSupervisor.Application.Interfaces;
using QCSupervisor.Domain.Entities;
using System.Collections.Concurrent;

namespace QCSupervisor.Application.Services;

public class InspectionService : IHostedService
{
    private readonly IImageAcquisition _imageAcquisition;
    private readonly IImageProcessor _imageProcessor;
    private readonly IDecisionEngine _decisionEngine;
    private readonly IHubContext<KpiHub> _kpiHubContext;

    // KPI-related fields
    private long _totalInspected;
    private long _totalAccepted;
    private long _totalRejected;
    private readonly ConcurrentQueue<DateTime> _inspectionTimestamps = new();
    private Timer? _kpiTimer;
    private ArticleConfig _activeConfig = new() { Name = "Default" }; // Placeholder config

    public InspectionService(IImageAcquisition imageAcquisition, IImageProcessor imageProcessor, IDecisionEngine decisionEngine, IHubContext<KpiHub> kpiHubContext)
    {
        _imageAcquisition = imageAcquisition;
        _imageProcessor = imageProcessor;
        _decisionEngine = decisionEngine;
        _kpiHubContext = kpiHubContext;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _imageAcquisition.FrameReceived += OnFrameReceived;
        _imageAcquisition.StartAsync(cancellationToken);

        // Timer to calculate and broadcast KPIs every second
        _kpiTimer = new Timer(BroadcastKpis, null, TimeSpan.Zero, TimeSpan.FromSeconds(1));

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _kpiTimer?.Change(Timeout.Infinite, 0);
        _imageAcquisition.StopAsync();
        _imageAcquisition.FrameReceived -= OnFrameReceived;
        return Task.CompletedTask;
    }

    private async Task OnFrameReceived(Domain.Dtos.ImageFrame frame)
    {
        // Full pipeline execution
        var inspectionResult = await _imageProcessor.ProcessAsync(frame, _activeConfig, CancellationToken.None);
        var decision = _decisionEngine.Evaluate(inspectionResult, _activeConfig);

        // Update counters
        Interlocked.Increment(ref _totalInspected);
        if (decision.IsAccepted)
        {
            Interlocked.Increment(ref _totalAccepted);
        }
        else
        {
            Interlocked.Increment(ref _totalRejected);
        }

        _inspectionTimestamps.Enqueue(DateTime.UtcNow);
    }

    private void BroadcastKpis(object? state)
    {
        // Remove timestamps older than 1 minute
        while (_inspectionTimestamps.TryPeek(out var timestamp) && timestamp < DateTime.UtcNow.AddMinutes(-1))
        {
            _inspectionTimestamps.TryDequeue(out _);
        }

        var kpi = new KpiDto
        {
            TotalInspected = Interlocked.Read(ref _totalInspected),
            TotalAccepted = Interlocked.Read(ref _totalAccepted),
            TotalRejected = Interlocked.Read(ref _totalRejected),
            InspectionsPerMinute = _inspectionTimestamps.Count,
            RejectionRate = _totalInspected > 0 ? (double)_totalRejected / _totalInspected * 100 : 0
        };

        // Broadcast to all clients
        _kpiHubContext.Clients.All.SendAsync("ReceiveKpiUpdate", kpi);
    }
}
