using Microsoft.SemanticKernel;

// 1. BUILD THE BRAIN
var builder = Kernel.CreateBuilder();
builder.AddAzureOpenAIChatCompletion(
    deploymentName: "gpt-4o",
    endpoint: Environment.GetEnvironmentVariable("AZURE_OPENAI_ENDPOINT")!,
    apiKey: Environment.GetEnvironmentVariable("AZURE_OPENAI_API_KEY")!
);

// 2. ADD THE TOOLS
builder.Plugins.AddFromType<SearchPlugin>();
var kernel = builder.Build();

// 3. RUN THE ORCHESTRATOR (agent loop)
var settings = new OpenAIPromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

var result = await kernel.InvokePromptAsync(
    "What is the current weather in Milan?",
    new KernelArguments(settings)
);

Console.WriteLine(result);

// THE TOOL — a plain C# class
public class SearchPlugin
{
    [KernelFunction, Description("Searches for current information")]
    public string Search([Description("Search query")] string query)
        => $"Simulated result for: {query}";
}
