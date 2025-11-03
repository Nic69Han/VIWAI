namespace QCSupervisor.Domain.Entities;

/// <summary>
/// Represents the configuration for a specific type of article to be inspected.
/// </summary>
public class ArticleConfig
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public List<InspectionRule> Rules { get; set; } = new();
}

/// <summary>
/// Defines a specific rule and its parameters for an inspection.
/// </summary>
public class InspectionRule
{
    public string Name { get; set; } = string.Empty;
    public bool IsEnabled { get; set; }
    // Example parameters: "Threshold": "128", "MinContourArea": "50"
    public Dictionary<string, string> Parameters { get; set; } = new();
}
