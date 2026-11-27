namespace PromptEngineering.StructuredOutput;

public static class ResponseParser
{
    public static string CleanJson(string text)
    {
        text = text.Trim();
        
        // Remove markdown code fences if present
        if (text.StartsWith("```"))
        {
            var firstLineEnd = text.IndexOf('\n');
            if (firstLineEnd > -1)
            {
                text = text.Substring(firstLineEnd + 1);
            }
            
            if (text.EndsWith("```"))
            {
                text = text.Substring(0, text.Length - 3);
            }
        }
        
        return text.Trim();
    }
}
