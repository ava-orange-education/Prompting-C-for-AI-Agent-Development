using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using OpenAI;

// The minimal two-agent reflection loop from Chapter 4: an engineer agent writes
// code and a reviewer agent critiques it. Splitting the work across two focused
// agents is the "separation of concerns" idea applied to prompting.

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Set the OPENAI_API_KEY environment variable to run this sample.");
    return;
}

// One shared chat client backs both agents; each agent's role comes from its
// system message, not from a different model.
var chatClient = new OpenAIClient(apiKey).GetChatClient("gpt-4o");

// The engineer writes C# in response to a request.
var engineer = new OpenAIChatAgent(
        chatClient: chatClient,
        name: "engineer",
        systemMessage: "You are a C# engineer. Write clear, correct code.")
    .RegisterMessageConnector();

// The reviewer critiques the engineer's code and asks for fixes, replying
// APPROVE once it is satisfied so the loop can stop early.
var reviewer = new OpenAIChatAgent(
        chatClient: chatClient,
        name: "reviewer",
        systemMessage: "You are a senior reviewer. Point out bugs and suggest "
                     + "improvements. Reply with exactly APPROVE when satisfied.")
    .RegisterMessageConnector();

// The conversation starts from a user request and alternates between agents.
IMessage lastMessage = new TextMessage(
    Role.User,
    "Write a C# method that reverses a singly linked list.",
    from: "User");

for (int round = 1; round <= 4; round++)
{
    var code = await engineer.SendAsync(lastMessage);
    lastMessage = code;
    Console.WriteLine($"\n[engineer]\n{code.GetContent()}");

    var review = await reviewer.SendAsync(lastMessage);
    lastMessage = review;
    Console.WriteLine($"\n[reviewer]\n{review.GetContent()}");

    // A stop condition keeps the two agents from looping forever.
    if (review.GetContent()?.Contains("APPROVE") == true)
    {
        Console.WriteLine("\nReviewer approved the code.");
        break;
    }
}
