using QCSupervisor.Application.Interfaces;
using QCSupervisor.Domain.Dtos;

namespace QCSupervisor.Infrastructure.Services;

public class CameraSimulator : IImageAcquisition
{
    public event Func<ImageFrame, Task>? FrameReceived;
    private CancellationTokenSource? _cts;
    private Task? _simulationTask;
    private long _frameCounter = 0;

    public Task StartAsync(CancellationToken ct)
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        _simulationTask = Task.Run(async () =>
        {
            while (!_cts.Token.IsCancellationRequested)
            {
                // Simulate 10 FPS
                await Task.Delay(100, _cts.Token);

                var frame = new ImageFrame
                {
                    CameraId = "Sim-01",
                    FrameNumber = ++_frameCounter,
                    // In a real simulator, we'd generate a test image. For now, an empty array is fine.
                    ImageData = GenerateTestImage(640, 480),
                    Width = 640,
                    Height = 480
                };

                if (FrameReceived != null)
                {
                    await FrameReceived.Invoke(frame);
                }
            }
        }, _cts.Token);

        Console.WriteLine("CameraSimulator started.");
        return Task.CompletedTask;
    }

    public Task StopAsync()
    {
        if (_cts != null && !_cts.IsCancellationRequested)
        {
            _cts.Cancel();
        }

        Console.WriteLine("CameraSimulator stopped.");
        return _simulationTask ?? Task.CompletedTask;
    }

    private byte[] GenerateTestImage(int width, int height)
    {
        // Create a simple black image with a white diagonal line for visualization
        var data = new byte[width * height];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Simple pattern
                data[y * width + x] = (x == y || x == (width - y)) ? (byte)255 : (byte)0;
            }
        }
        return data;
    }
}
