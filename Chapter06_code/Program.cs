// Chapter 6 Hands-On: System Admin Agent
// This program demonstrates an autonomous agent using Semantic Kernel
// with AutoInvokeKernelFunctions to diagnose and fix server issues.

using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;

// Build the Kernel
var builder = Kernel.CreateBuilder();
builder.AddOpenAIChatCompletion("gpt-4o", Environment.GetEnvironmentVariable("OPENAI_API_KEY")!);

var kernel = builder.Build();

// Import the System Admin Plugin
kernel.ImportPluginFromType<SystemAdminPlugin>();

// Enable automatic function calling - the AI decides which functions to call
var settings = new OpenAIPromptExecutionSettings
{
    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
};

Console.WriteLine("=== System Admin Agent ===");
Console.WriteLine("Checking system health...\n");

// Let the AI autonomously diagnose and fix issues
var result = await kernel.InvokePromptAsync(
    "You are a system administrator. Check the system logs and fix any critical issues you find. Report back what you did.",
    new KernelArguments(settings));

Console.WriteLine(result);
