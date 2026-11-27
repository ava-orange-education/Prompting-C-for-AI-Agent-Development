using CustomerSupportAgent.Data;
using CustomerSupportAgent.Plugins;
using CustomerSupportAgent.Rag;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

// Composition root for the Autonomous Customer Support Agent. It wires together
// the AI (Semantic Kernel), the knowledge base (RAG), and the action plugins
// (orders and refunds), then runs an interactive conversation loop.

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set the OPENAI_API_KEY environment variable to run this sample.");
    return;
}

// Register the chat model and the embedding model on one Kernel.
var builder = Kernel.CreateBuilder();
builder.AddOpenAIChatCompletion(modelId: "gpt-4.1", apiKey: apiKey);
builder.AddOpenAIEmbeddingGenerator(modelId: "text-embedding-3-small", apiKey: apiKey);
Kernel kernel = builder.Build();

// Set up the order database with a few seeded orders in mixed states.
using var db = new SupportDbContext();
db.EnsureSeeded();

// Build the knowledge base and ingest a handful of short policy documents.
var embeddings = kernel.GetRequiredService<IEmbeddingGenerator<string, Embedding<float>>>();
var knowledgeBase = new InMemoryKnowledgeBase(embeddings);
await knowledgeBase.IngestAsync(new[]
{
    "Returns are accepted within 30 days of delivery for a full refund.",
    "Shipping is free on orders over 50 euros and takes three to five business days.",
    "Refunds are only issued for orders that have been delivered.",
    "Digital gift cards are non-refundable once the code has been revealed."
});

// Register the tools. Instances are used because each plugin has dependencies.
kernel.Plugins.AddFromObject(new KnowledgePlugin(knowledgeBase), "Knowledge");
kernel.Plugins.AddFromObject(new OrderPlugin(db), "Orders");
kernel.Plugins.AddFromObject(new RefundPlugin(db), "Refunds");

// Auto function calling lets the model decide, per turn, whether to retrieve,
// look up an order, or issue a refund.
var chat = kernel.GetRequiredService<IChatCompletionService>();
var settings = new OpenAIPromptExecutionSettings
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
};

// The system message sets the persona and rules once; chat history gives the
// agent short-term memory so "refund it" resolves to the order just discussed.
var history = new ChatHistory(
    "You are a helpful customer support agent for an online store. "
    + "Answer policy questions using the Knowledge plugin only. "
    + "Use the Orders and Refunds plugins for anything about a specific order. "
    + "If you do not have the information, say so plainly.");

Console.WriteLine("Customer Support Agent. Type 'exit' to quit.");
Console.WriteLine("Try: 'What is your return policy?' or 'Refund order 1002'.\n");

while (true)
{
    Console.Write("You: ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }

    history.AddUserMessage(input);
    var reply = await chat.GetChatMessageContentAsync(history, settings, kernel);
    Console.WriteLine($"Agent: {reply}\n");
    history.AddAssistantMessage(reply.Content ?? string.Empty);
}
