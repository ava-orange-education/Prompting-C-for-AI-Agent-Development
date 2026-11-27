using ChainOfThought.Templates;
using ChainOfThought.Services;
using Microsoft.Extensions.Configuration;
using OpenAI;
using Serilog;

// ── 1. LOGGING ──────────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("cot_sessions.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

Log.Information("Chain of Thought Reasoning App Starting...");

try
{
    // ── 2. CONFIGURATION ────────────────────────────────────────────────────
    var config = new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

    var apiKey = config["AI:OpenAI:ApiKey"];
    var modelId = config["AI:OpenAI:ModelId"] ?? "gpt-4o-mini";

    var client = new OpenAIClient(apiKey);
    var chatClient = client.GetChatClient(modelId);

    // ── 3. DISPLAY BANNER ────────────────────────────────────────────
    Console.WriteLine("╔══════════════════════════════════════════════════╗");
    Console.WriteLine("║  Chain of Thought Reasoning System                  ║");
    Console.WriteLine("║  Powered by GPT-4o-mini                             ║");
    Console.WriteLine("╚══════════════════════════════════════════════════╝");
    Console.WriteLine();
    Console.WriteLine("This system solves complex problems using step-by-step reasoning.");
    Console.WriteLine("Type 'exit' to quit.");
    Console.WriteLine();

    // ── 4. INTERACTIVE LOOP ──────────────────────────────────────────────────
    while (true)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Enter a problem to solve:");
        Console.ResetColor();
        Console.Write("> ");

        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        Log.Information("Problem: {Problem}", input);
        Console.WriteLine();
        Console.WriteLine("🤔 Thinking step-by-step...");
        Console.WriteLine();

        try
        {
            // Build Chain of Thought prompt and call API
            var messages = ChainOfThoughtTemplate.Build(input);
            var response = await chatClient.CompleteChatAsync(messages);
            var rawResponse = response.Value.Content[0].Text;

            Log.Information("Raw Response: {Response}", rawResponse);

            // Parse the structured reasoning response
            var (steps, finalAnswer) = CoTResponseParser.Parse(rawResponse);

            // Display reasoning steps
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("💭 Reasoning Process:");
            Console.ResetColor();

            for (int i = 0; i < steps.Count; i++)
            {
                Console.WriteLine($"   Step {i + 1}: {steps[i]}");
                Console.WriteLine();
            }

            // Display final answer
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("✓ FINAL ANSWER:");
            Console.WriteLine($"   {finalAnswer}");
            Console.ResetColor();

            // Show token usage
            if (response.Value.Usage != null)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine();
                Console.WriteLine($"[Tokens: {response.Value.Usage.InputTokenCount} in, " +
                                $"{response.Value.Usage.OutputTokenCount} out]");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("───────────────────────────────────────────────────────");
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error processing request");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Error: {ex.Message}");
            Console.ResetColor();
        }
    }

    Console.WriteLine("Goodbye!");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application failed");
    return 1;
}
finally
{
    Log.CloseAndFlush();
}

return 0;
