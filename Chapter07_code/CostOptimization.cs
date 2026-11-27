using System;
using System.Threading.Tasks;
using AutoGen.Core;
using AutoGen.OpenAI;
using OpenAI;

namespace Chapter07_ThinkingLikeAProfessional
{
    public enum QueryComplexity
    {
        Simple,
        Medium,
        Complex
    }

    public class CostAwareAiRouter
    {
        private readonly IChatClient _localSlm;    // e.g. Phi-3 (Free, local)
        private readonly IChatClient _cloudLlm;    // e.g. GPT-4o (Paid, cloud)

        public CostAwareAiRouter(IChatClient localSlm, IChatClient cloudLlm)
        {
            _localSlm = localSlm;
            _cloudLlm = cloudLlm;
        }

        public async Task<string> ProcessQuery(string queryText, QueryComplexity complexity)
        {
            // Routing logic based on query complexity
            var response = complexity switch
            {
                QueryComplexity.Simple => 
                    await _localSlm.CompleteChatAsync(queryText),
                    
                QueryComplexity.Medium => 
                    await _cloudLlm.CompleteChatAsync(queryText),
                    
                QueryComplexity.Complex => 
                    await _cloudLlm.CompleteChatAsync(queryText),
                    
                _ => throw new ArgumentOutOfRangeException()
            };
            
            return response.Value.Content[0].Text;
        }
    }
}
