namespace PromptEngineering.Templates;
using OpenAI.Chat;

public abstract class PromptTemplate
{
    protected abstract string SystemMessage { get; }
    protected abstract string UserMessageTemplate { get; }

    public virtual List<ChatMessage> Build(Dictionary<string, string> variables)
    {
        var messages = new List<ChatMessage>();

        // Add system message if present
        if (!string.IsNullOrEmpty(SystemMessage))
        {
            messages.Add(new SystemChatMessage(SystemMessage));
        }

        // Build user message by replacing variables
        var userMessage = UserMessageTemplate;
        foreach (var (key, value) in variables)
        {
            userMessage = userMessage.Replace($"{{{key}}}", value);
        }

        messages.Add(new UserChatMessage(userMessage));

        return messages;
    }

    public List<ChatMessage> Build(params (string key, string value)[] variables)
    {
        var dict = variables.ToDictionary(v => v.key, v => v.value);
        return Build(dict);
    }
}
