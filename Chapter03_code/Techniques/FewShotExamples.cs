namespace PromptEngineering.Techniques;

public static class FewShotExamples
{
    public static string EntityExtractionPrompt =>
        @"Extract the superhero alias and secret identity from the text.

Example 1:
Input: The Daily Planet reported that Superman saved the train. Clark Kent was nowhere to be seen.
Output: { ""alias"": ""Superman"", ""identity"": ""Clark Kent"" }

Example 2:
Input: Billionaire Bruce Wayne hosted a gala, but Batman was spotted fighting crime in the narrows.
Output: { ""alias"": ""Batman"", ""identity"": ""Bruce Wayne"" }

Example 3:
Input: Peter Parker was late for class again, claiming Spider-Man business.
Output: { ""alias"": ""Spider-Man"", ""identity"": ""Peter Parker"" }

Now process this:
Input: {input}
Output:";

    public static string CodeStylePrompt =>
        @"Convert the comments to XML documentation format.

Example:
Input: // This method validates email addresses
Output: /// <summary>Validates email addresses</summary>

Input: // Returns true if the user has admin privileges
Output: /// <summary>Returns true if the user has admin privileges</summary>

Now convert:
Input: {comment}
Output:";
}
