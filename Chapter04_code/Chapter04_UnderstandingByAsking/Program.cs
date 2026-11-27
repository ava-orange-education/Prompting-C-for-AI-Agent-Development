using Chapter04_Understanding.Plugins;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

// This runnable sample demonstrates the central idea of the chapter: the Kernel
// is an orchestrator that routes a request through registered plugins and
// connectors. Here the model decides, on its own, to call the WeatherPlugin.

// Configuration comes from an environment variable so no secret is hardcoded.
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set the OPENAI_API_KEY environment variable to run this sample.");
    return;
}

// A Connector: this single line teaches the Kernel how to talk to OpenAI.
// Swapping it for AddAzureOpenAIChatCompletion would change nothing else below.
var builder = Kernel.CreateBuilder();
builder.AddOpenAIChatCompletion(modelId: "gpt-4.1", apiKey: apiKey);
Kernel kernel = builder.Build();

// A Plugin: a group of native C# functions the Kernel may now call.
kernel.ImportPluginFromType<WeatherPlugin>("Weather");

// Auto tells the Kernel it may invoke any registered function if the model asks.
var settings = new OpenAIPromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

Console.WriteLine("Asking the model a weather question it can only answer via the tool...\n");

// The model sees the question plus the tool descriptions, requests the tool,
// the Kernel executes it, and the model turns the result into a natural answer.
var answer = await kernel.InvokePromptAsync(
    "Should I take an umbrella in Verona today?",
    new(settings));

Console.WriteLine(answer);
