using Chapter04_Understanding.Plugins;
using Microsoft.SemanticKernel;

namespace Chapter04_Understanding.Snippets;

// Mirrors the "Semantic Kernel Architecture" section: registering a connector
// and a plugin, then building the orchestrator. Each line maps to one role in
// the architecture (connector, plugin, orchestrator).
public static class SkArchitectureSnippet
{
    public static Kernel BuildKernel(string apiKey)
    {
        // The builder is where we register everything, like WebApplicationBuilder.
        var builder = Kernel.CreateBuilder();

        // A Connector: teaches the Kernel how to speak to OpenAI. Swapping this
        // for AddAzureOpenAIChatCompletion would leave the rest untouched.
        builder.AddOpenAIChatCompletion(modelId: "gpt-4.1", apiKey: apiKey);

        // Build produces the orchestrator that holds all registered services.
        Kernel kernel = builder.Build();

        // A Plugin: a group of related functions the Kernel can now call.
        kernel.ImportPluginFromType<TimePlugin>("Time");

        return kernel;
    }
}
