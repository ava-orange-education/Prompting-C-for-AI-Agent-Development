using Chapter04_Understanding.Plugins;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace Chapter04_Understanding.Snippets;

// Mirrors the "Automatic Function Calling" section. Enabling
// FunctionChoiceBehavior.Auto lets the model request a registered function;
// the Kernel is what actually executes it and stays in control.
public static class AutoFunctionCallingSnippet
{
    public static async Task<string> AskWithToolsAsync(Kernel kernel, string question)
    {
        // Register a plugin whose [KernelFunction] methods carry clear [Description]s.
        kernel.ImportPluginFromType<WeatherPlugin>("Weather");

        // Auto tells the Kernel it may call any registered function if the model asks.
        var settings = new OpenAIPromptExecutionSettings
        {
            FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
        };

        var answer = await kernel.InvokePromptAsync(question, new(settings));
        return answer.ToString();
    }
}
