using OpenAI.Chat;

namespace ChainOfThought.Templates;

/// <summary>
/// Builds a Chain of Thought (CoT) prompt that instructs the LLM to show
/// its reasoning process step-by-step before providing a final answer.
/// </summary>
public class ChainOfThoughtTemplate
{
    private const string SystemPrompt = @"You are an expert problem solver.

When given a problem, you MUST think through it step by step before providing a final answer.

Use this exact format:
STEP 1: [describe first step and reasoning]
STEP 2: [describe second step and reasoning]
...
FINAL ANSWER: [conclusive answer]

Take your time. Show all intermediate steps.";

    /// <summary>
    /// Builds the message list for a given problem, including the CoT system prompt.
    /// </summary>
    public static List<ChatMessage> Build(string problem)
    {
        return new List<ChatMessage>
        {
            new SystemChatMessage(SystemPrompt),
            new UserChatMessage($@"Solve this problem using step-by-step reasoning:

Problem: {problem}

Remember to show your steps and end with 'FINAL ANSWER:'.")
        };
    }
}
