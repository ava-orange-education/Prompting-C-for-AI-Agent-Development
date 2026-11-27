namespace PromptEngineering.Techniques;

public static class ReActExample
{
    public static string ReActPrompt =>
        @"You have access to these tools:
- Search(query): Searches the web
- Calculate(expression): Evaluates math expressions

To solve a problem, alternate between Thought and Action:

Thought: [your reasoning]
Action: [tool to use]
Observation: [tool result]
... repeat Thought/Action/Observation as needed ...
Final Answer: [final response]

Example:
Question: What is the population of the capital of France?

Thought: I need to find the capital of France first.
Action: Search(""capital of France"")
Observation: The capital of France is Paris.

Thought: Now I need the population of Paris.
Action: Search(""population of Paris"")
Observation: Paris has approximately 2.1 million people.

Final Answer: The capital of France is Paris, with a population of approximately 2.1 million.

Now answer this:
Question: {question}";
}
