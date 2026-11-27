using System.ComponentModel;
using CustomerSupportAgent.Rag;
using Microsoft.SemanticKernel;

namespace CustomerSupportAgent.Plugins;

// Exposes the retrieval pipeline as a tool the model can call. The agent uses
// this for policy questions, keeping "knowing" (retrieval) separate from
// "doing" (the order and refund plugins).
public class KnowledgePlugin(InMemoryKnowledgeBase knowledgeBase)
{
    [KernelFunction, Description(
        "Searches the support knowledge base for policy information relevant to a question. "
        + "Use this for questions about returns, shipping, or general policy.")]
    public async Task<string> SearchPoliciesAsync(
        [Description("The user's policy question.")] string question)
    {
        var hits = await knowledgeBase.SearchAsync(question);
        return hits.Count == 0
            ? "No relevant policy information was found in the knowledge base."
            : string.Join("\n---\n", hits);
    }
}
