namespace PromptEngineering.StructuredOutput;

public class JsonGenerationPrompt
{
    public static string Create<T>(string instruction, string input)
    {
        var jsonExample = GetJsonExample<T>();
        
        return $@"You are a JSON extraction bot.

Task: {instruction}

Output format (valid JSON only):
{jsonExample}

Rules:
1. Return ONLY the JSON object
2. Do not include markdown code fences
3. Do not include explanations
4. Ensure all strings are properly escaped
5. Use null for missing values

Input: {input}

JSON:";
    }

    private static string GetJsonExample<T>()
    {
        // Use System.Text.Json to generate example
        var example = Activator.CreateInstance<T>();
        return System.Text.Json.JsonSerializer.Serialize(example, new System.Text.Json.JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
    }
}
