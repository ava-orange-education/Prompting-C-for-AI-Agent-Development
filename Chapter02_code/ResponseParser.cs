using System.Text.Json;

namespace HelloAI.Services;

/// <summary>
/// Utilities for cleaning and parsing LLM responses.
/// LLMs often wrap output in markdown code fences even when asked not to.
/// </summary>
public static class ResponseParser
{
    /// <summary>
    /// Removes markdown code fences from LLM output.
    /// Handles ```json, ```csharp, and plain ``` wrappers.
    /// </summary>
    public static string CleanMarkdown(string llmOutput)
    {
        var cleaned = llmOutput.Trim();

        // Remove opening code fence with optional language identifier
        if (cleaned.StartsWith("```"))
        {
            var firstNewline = cleaned.IndexOf('\n');
            if (firstNewline > 0)
                cleaned = cleaned[(firstNewline + 1)..];
        }

        // Remove closing code fence
        if (cleaned.EndsWith("```"))
            cleaned = cleaned[..^3];

        return cleaned.Trim();
    }

    /// <summary>
    /// Attempts to parse LLM output as JSON, cleaning markdown if needed.
    /// </summary>
    public static T? ParseJson<T>(string llmOutput) where T : class
    {
        var cleaned = CleanMarkdown(llmOutput);
        try
        {
            return JsonSerializer.Deserialize<T>(cleaned,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
