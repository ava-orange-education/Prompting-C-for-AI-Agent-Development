using System.ClientModel;
using System.Net;
using Azure.AI.OpenAI;
using HelloAI.Configuration;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using Polly;
using Polly.Retry;

namespace HelloAI.Services;

/// <summary>
/// Creates and configures AI chat clients with built-in resilience.
/// Supports both OpenAI and Azure OpenAI providers.
/// </summary>
public class AIClientFactory
{
    private readonly AIServiceOptions _options;
    private readonly ResiliencePipeline _resiliencePipeline;

    public AIClientFactory(IOptions<AIServiceOptions> options)
    {
        _options = options.Value;

        // Configure Polly resilience: retry on 429 with exponential backoff
        _resiliencePipeline = new ResiliencePipelineBuilder()
            .AddRetry(new RetryStrategyOptions
            {
                MaxRetryAttempts = 3,
                Delay = TimeSpan.FromSeconds(2),
                BackoffType = DelayBackoffType.Exponential,
                ShouldHandle = new PredicateBuilder()
                    .Handle<ClientResultException>(ex =>
                        ex.Message.Contains("429") ||
                        ex.Message.Contains("Too Many Requests"))
                    .Handle<HttpRequestException>(ex =>
                        ex.StatusCode == HttpStatusCode.TooManyRequests),
                OnRetry = args =>
                {
                    Console.WriteLine(
                        $"⚠ Rate limited. Retrying in {args.RetryDelay.TotalSeconds:F1}s " +
                        $"(attempt {args.AttemptNumber + 1}/3)...");
                    return ValueTask.CompletedTask;
                }
            })
            .AddTimeout(TimeSpan.FromSeconds(30))
            .Build();
    }

    /// <summary>
    /// Creates a ChatClient configured for the specified provider.
    /// </summary>
    public ChatClient CreateChatClient()
    {
        return _options.Provider.ToLowerInvariant() switch
        {
            "azure" => CreateAzureClient(),
            "openai" => CreateOpenAIClient(),
            _ => throw new InvalidOperationException(
                $"Unknown AI provider: '{_options.Provider}'. Use 'OpenAI' or 'Azure'.")
        };
    }

    /// <summary>
    /// Sends a chat completion with Polly resilience (retry + timeout).
    /// </summary>
    public async Task<ChatCompletion> SendWithResilienceAsync(
        ChatClient client,
        List<ChatMessage> messages,
        ChatCompletionOptions? options = null)
    {
        return await _resiliencePipeline.ExecuteAsync(async ct =>
        {
            return await client.CompleteChatAsync(messages, options, ct);
        });
    }

    private ChatClient CreateAzureClient()
    {
        var azure = _options.Azure;
        var client = new AzureOpenAIClient(
            new Uri(azure.Endpoint),
            new ApiKeyCredential(azure.ApiKey));
        return client.GetChatClient(azure.DeploymentName);
    }

    private ChatClient CreateOpenAIClient()
    {
        var openai = _options.OpenAI;
        var client = new OpenAIClient(openai.ApiKey);
        return client.GetChatClient(openai.ModelId);
    }
}
