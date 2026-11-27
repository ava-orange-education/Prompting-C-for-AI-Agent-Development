using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

/// <summary>
/// Demonstrates Multimodal Plugin capabilities.
/// Enables the AI to analyze images using vision models.
/// </summary>
public class VisionPlugin
{
    [KernelFunction, Description("Describes the content of an image.")]
    public async Task<string> DescribeImage(
        Kernel kernel,
        [Description("URL of the image")] string imageUrl)
    {
        var chatService = kernel.GetRequiredService<IChatCompletionService>();

        var message = new ChatMessageContentItemCollection
        {
            new TextContent("Describe this image in detail."),
            new ImageContent(new Uri(imageUrl))
        };

        var result = await chatService.GetChatMessageContentAsync(
            new ChatHistory { new ChatMessageContent(AuthorRole.User, message) });

        return result.Content ?? "Unable to describe image.";
    }
}
