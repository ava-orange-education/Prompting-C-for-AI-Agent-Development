namespace PromptEngineering.Templates.Classification;
using PromptEngineering.Templates;

public class SupportTicketClassificationTemplate : PromptTemplate
{
   protected override string SystemMessage =>
        "You are an expert at classifying customer support tickets.";

    protected override string UserMessageTemplate =>
        @"Classify this support ticket into one category.

Examples:
Ticket: ""My password reset link expired""
Category: Authentication

Ticket: ""The app crashes when I upload a large file""
Category: Bug

Ticket: ""How do I export my data to CSV?""
Category: Feature_Request

Ticket: ""Your service is too expensive""
Category: Billing

Now classify:
Ticket: ""{ticket}""
Category:";
}
