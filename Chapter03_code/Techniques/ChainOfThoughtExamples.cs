namespace PromptEngineering.Techniques;

public static class ChainOfThoughtExamples
{
    public static string MathProblem =>
        @"Solve this problem step by step. Show your reasoning for each step.

Problem: A software license costs $120. If we buy 15 licenses and get a 15% bulk discount, 
what is the total cost?

Let's solve this step by step:
1) First, calculate the cost without discount: 15 × $120 = $1,800
2) Calculate the discount amount: $1,800 × 15% = $270
3) Subtract discount from original: $1,800 - $270 = $1,530

Therefore, the total cost is $1,530.

Now solve this problem with the same step-by-step approach:
Problem: {problem}";

    public static string DebuggingPrompt =>
        @"Analyze this C# code for bugs. Think through it step by step:

1. First, describe what the code is trying to do
2. Trace through the execution flow
3. Identify any logical errors or edge cases
4. Provide the fix

Code:
{code}

Analysis:";
}
