using System.Text.RegularExpressions;

namespace ChainOfThought.Services;

/// <summary>
/// Parses the structured Chain of Thought response from the LLM,
/// extracting numbered reasoning steps and the final answer.
/// </summary>
public class CoTResponseParser
{
    /// <summary>
    /// Parses a raw CoT response into discrete reasoning steps and a final answer.
    /// </summary>
    /// <param name="response">Raw LLM response text.</param>
    /// <returns>A tuple of (Steps list, FinalAnswer string).</returns>
    public static (List<string> Steps, string FinalAnswer) Parse(string response)
    {
        var steps = new List<string>();
        var finalAnswer = "";

        // Extract steps using regex — handles "STEP 1:", "STEP 2:", etc.
        var stepMatches = Regex.Matches(response, @"STEP\s+\d+:\s*(.+?)(?=\nSTEP|\nFINAL|$)", RegexOptions.Singleline);
        foreach (Match match in stepMatches)
        {
            steps.Add(match.Groups[1].Value.Trim());
        }

        // Extract final answer
        var finalMatch = Regex.Match(response, @"FINAL ANSWER:\s*(.+)", RegexOptions.Singleline);
        if (finalMatch.Success)
        {
            finalAnswer = finalMatch.Groups[1].Value.Trim();
        }

        return (steps, finalAnswer);
    }
}
