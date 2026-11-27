namespace PromptEngineering.StructuredOutput;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

public static class StructuredOutputValidator
{
    public static T? DeserializeAndValidate<T>(string llmOutput, out List<string> errors)
    {
        errors = new List<string>();

        // Step 1: Clean the output
        var cleaned = ResponseParser.CleanJson(llmOutput);

        // Step 2: Try to parse as JSON
        try
        {
            var result = JsonSerializer.Deserialize<T>(cleaned);
            
            // Step 3: Validate the object (if using DataAnnotations)
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(result!);
            
            if (!Validator.TryValidateObject(result!, validationContext, validationResults, true))
            {
                errors = validationResults.Select(v => v.ErrorMessage ?? "Unknown error").ToList();
                return default;
            }

            return result;
        }
        catch (JsonException ex)
        {
            errors.Add($"Invalid JSON: {ex.Message}");
            return default;
        }
    }
}
