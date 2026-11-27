namespace HelloAI.Configuration;

/// <summary>
/// Configuration options for AI service connections.
/// Bound from appsettings.json and User Secrets via the Options pattern.
/// </summary>
public class AIServiceOptions
{
    public const string SectionName = "AI";

    /// <summary>"OpenAI" or "Azure"</summary>
    public string Provider { get; set; } = "OpenAI";

    public OpenAIOptions OpenAI { get; set; } = new();
    public AzureOpenAIOptions Azure { get; set; } = new();
}

public class OpenAIOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string ModelId { get; set; } = "gpt-4o-mini";
}

public class AzureOpenAIOptions
{
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public string DeploymentName { get; set; } = "gpt-4o-mini";
}
