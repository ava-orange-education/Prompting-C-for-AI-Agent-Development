using HelloAI.Configuration;
using HelloAI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OpenAI.Chat;
using Serilog;

// ── 1. LOGGING ──────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("ai_interactions.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

Log.Information("Starting AI Agent Environment...");

// ── 2. CONFIGURATION ────────────────────────────────────────
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddUserSecrets<Program>()
    .AddEnvironmentVariables()
    .Build();

// ── 3. DEPENDENCY INJECTION ─────────────────────────────────
var services = new ServiceCollection();
services.Configure<AIServiceOptions>(config.GetSection(AIServiceOptions.SectionName));
services.AddSingleton<AIClientFactory>();
var provider = services.BuildServiceProvider();

// ── 4. CREATE CLIENT ────────────────────────────────────────
var factory = provider.GetRequiredService<AIClientFactory>();
ChatClient chatClient;

try
{
    chatClient = factory.CreateChatClient();
    Log.Information("AI Client created successfully for provider: {Provider}",
        config["AI:Provider"] ?? "OpenAI");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Failed to create AI Client. Check your API keys.");
    Console.WriteLine($"❌ Setup failed: {ex.Message}");
    Console.WriteLine("Run 'dotnet user-secrets list' to verify your keys.");
    return;
}

// ── 5. INTERACTIVE LOOP ─────────────────────────────────────
Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║   AI Agent Environment Setup Complete    ║");
Console.WriteLine("║   Type a question, or 'exit' to quit.   ║");
Console.WriteLine("╚══════════════════════════════════════════╝");
Console.WriteLine();

while (true)
{
    Console.Write("You > ");
    var input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        break;

    Log.Information("User Input: {Input}", input);
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("Thinking...");
    Console.ResetColor();

    try
    {
        List<ChatMessage> messages = [new UserChatMessage(input)];
        var completion = await factory.SendWithResilienceAsync(chatClient, messages);

        var responseText = completion.Content[0].Text;

        // Display response
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nAI > {responseText}\n");
        Console.ResetColor();

        // Display token usage
        if (completion.Usage is not null)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(
                $"📊 Tokens: {completion.Usage.InputTokenCount} in / " +
                $"{completion.Usage.OutputTokenCount} out / " +
                $"{completion.Usage.TotalTokenCount} total");
            Console.ResetColor();

            Log.Information(
                "Response received. Tokens: {In}/{Out}/{Total}",
                completion.Usage.InputTokenCount,
                completion.Usage.OutputTokenCount,
                completion.Usage.TotalTokenCount);
        }

        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Log.Error(ex, "API Error for input: {Input}", input);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"❌ Error: {ex.Message}");
        Console.ResetColor();
    }
}

Log.Information("Session ended.");
Log.CloseAndFlush();
Console.WriteLine("Goodbye! Check ai_interactions.log for the full session log.");
