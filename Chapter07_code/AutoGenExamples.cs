using System;
using System.Linq;
using System.Threading.Tasks;
using AutoGen.Core;
using AutoGen.OpenAI;
using AutoGen.OpenAI.Extension;
using OpenAI;

namespace Chapter07_ThinkingLikeAProfessional
{
    public class AutoGenExamples
    {
        public static async Task RunReflectionPatternAsync()
        {
            Console.WriteLine("=== Reflection Pattern ===");
            var openAIClient = new OpenAIClient(Environment.GetEnvironmentVariable("OPENAI_API_KEY")!);
            var chatClient = openAIClient.GetChatClient("gpt-4o");

            var engineer = new OpenAIChatAgent(
                chatClient: chatClient,
                name: "Engineer",
                systemMessage: @"You are a senior C# engineer. When given a task:
            1. Write clean, production-ready C# code
            2. Include XML documentation comments
            3. Follow SOLID principles
            4. Include error handling
            
            Respond with ONLY the code.")
                .RegisterMessageConnector();

            var reviewer = new OpenAIChatAgent(
                chatClient: chatClient,
                name: "Reviewer",
                systemMessage: @"You are a principal C# engineer doing code review. When you receive code:
            1. Check for bugs, security issues, and performance problems
            2. Check for SOLID violations
            3. Suggest specific improvements with corrected code
            4. If the code is acceptable, respond with exactly: APPROVE")
                .RegisterMessageConnector();

            var task = "Write a C# class called EmailValidator that validates email addresses using regex, supports international domains, and throws custom exceptions.";

            IMessage? lastMessage = new TextMessage(Role.User, task, from: "User");

            for (int round = 1; round <= 3; round++)
            {
                var aiReply = await engineer.SendAsync(lastMessage);
                lastMessage = aiReply;
                Console.WriteLine($"\n[Engineer]:\n{aiReply.GetContent()}");

                var reviewReply = await reviewer.SendAsync(lastMessage);
                lastMessage = reviewReply;
                Console.WriteLine($"\n[Reviewer]:\n{reviewReply.GetContent()}");

                if (reviewReply.GetContent()?.Contains("APPROVE") == true)
                {
                    Console.WriteLine("\nCode approved!");
                    break;
                }
            }
        }

        public static async Task RunHumanInTheLoopAsync()
        {
            Console.WriteLine("\n=== Human-in-the-Loop ===");
            var openAIClient = new OpenAIClient(Environment.GetEnvironmentVariable("OPENAI_API_KEY")!);
            var chatClient = openAIClient.GetChatClient("gpt-4o");

            var humanProxy = new DefaultReplyAgent(name: "HumanProxy", defaultReply: "Approved")
                .RegisterMiddleware(async (msgs, options, agent, ct) =>
                {
                    var lastMsg = msgs.Last()?.GetContent();
                    Console.WriteLine($"\n🤖 Bot asks: {lastMsg}");
                    Console.Write("👤 Approve? (yes/no): ");
                    
                    var approval = Console.ReadLine()?.Trim().ToLower() == "yes" 
                        ? "Approved to proceed." 
                        : "Rejected by human supervisor.";
                        
                    return new TextMessage(Role.User, approval, from: agent.Name);
                });

            var actionAgent = new OpenAIChatAgent(
                chatClient: chatClient,
                name: "ActionAgent",
                systemMessage: @"You are a customer support agent that can take actions.
            When you need to perform a sensitive action (refunds, deletion), you MUST:
            1. Describe the action you want to take
            2. State the reason
            3. Ask the HumanProxy for authorization with: 'May I proceed? (yes/no)'
            
            Do not proceed without the HumanProxy saying 'Approved'.")
                .RegisterMessageConnector();
                
            var initialTask = new TextMessage(Role.User, "Process a refund for order #12345");
            var reply = await actionAgent.SendAsync(initialTask);
            Console.WriteLine($"[ActionAgent]: {reply.GetContent()}");
            
            // In a real app, logic links the HumanProxy back to respond.
            var proxyReply = await humanProxy.SendAsync(reply);
        }
        
        public static async Task RunMultiAgentTeamAsync()
        {
            Console.WriteLine("\n=== Multi-Agent Team (Ch 7.10) ===");
            var openAIClient = new OpenAIClient(Environment.GetEnvironmentVariable("OPENAI_API_KEY")!);
            var chatClient = openAIClient.GetChatClient("gpt-4o");

            var engineer = new OpenAIChatAgent(
                chatClient: chatClient,
                name: "Engineer",
                systemMessage: @"You are a C# engineer. Write clean, well-documented code.
            When you receive test failures or review feedback, fix the issues and resubmit.
            Always respond with the COMPLETE updated code.")
                .RegisterMessageConnector();

            var reviewer = new OpenAIChatAgent(
                chatClient: chatClient,
                name: "Reviewer",
                systemMessage: @"You are a senior code reviewer. Review C# code for bugs, security, and SOLID violations.
            If the code is acceptable, respond with exactly: LGTM
            Otherwise, list specific issues with line references.")
                .RegisterMessageConnector();

            var tester = new OpenAIChatAgent(
                chatClient: chatClient,
                name: "Tester",
                systemMessage: @"You are a QA engineer. When you receive C# code:
            1. Generate comprehensive xUnit tests
            2. Include edge cases
            When all tests would pass, respond with: ALL TESTS PASS")
                .RegisterMessageConnector();

            var task = "Create a C# ShoppingCart class that supports adding items, removing items, total with tax, and discount codes.";
            Console.WriteLine("\n=== TEAM WORKFLOW START ===\n");

            IMessage? currentMsg = new TextMessage(Role.User, task, from: "User");

            for (int round = 1; round <= 10; round++)
            {
                var engineerReply = await engineer.SendAsync(currentMsg);
                currentMsg = engineerReply;
                Console.WriteLine($"\n[Engineer]: {currentMsg.GetContent()?.Substring(0, Math.Min(200, currentMsg.GetContent()?.Length ?? 0))}...\n");

                var reviewerReply = await reviewer.SendAsync(currentMsg);
                currentMsg = reviewerReply;
                Console.WriteLine($"\n[Reviewer]: {currentMsg.GetContent()?.Substring(0, Math.Min(200, currentMsg.GetContent()?.Length ?? 0))}...\n");

                var testerReply = await tester.SendAsync(currentMsg);
                currentMsg = testerReply;
                Console.WriteLine($"\n[Tester]: {currentMsg.GetContent()?.Substring(0, Math.Min(200, currentMsg.GetContent()?.Length ?? 0))}...\n");

                if (reviewerReply.GetContent()?.Contains("LGTM") == true && 
                    testerReply.GetContent()?.Contains("ALL TESTS PASS") == true)
                {
                    Console.WriteLine("\n=== FINAL TEAM OUTPUT APPROVED ===");
                    break;
                }
            }
        }
    }
}
