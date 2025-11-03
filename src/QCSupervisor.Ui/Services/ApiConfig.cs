namespace QCSupervisor.Ui.Services;

public record ApiConfig
{
    public string BaseUrl { get; init; }

    public ApiConfig(string baseUrl)
    {
        BaseUrl = baseUrl;
    }
}
