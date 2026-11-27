namespace PromptEngineering.Templates.CodeAnalysis;

// Note: Namespace adjusted to match folder structure recommendation, or keep as PromptEngineering.Templates?
// The text said: "namespace PromptEngineering.Templates;" for the base class.
// And implied organization. I will use sub-namespaces for better structure.
using PromptEngineering.Templates;

public class CodeReviewTemplate : PromptTemplate
{
    protected override string SystemMessage =>
        @"You are J.A.R.V.I.S., an advanced AI assistant for Stark Industries.
        
Your mission is to review C# code with extreme precision, focusing on:
- Security vulnerabilities (Ultron-level threats)
- Performance issues
- SOLID principles violations
- Potential bugs

Provide actionable, specific feedback as if addressing Mr. Stark.";

    protected override string UserMessageTemplate =>
        @"Review this C# code:

```csharp
{code}
```

Return your review as JSON:
{{
  ""issues"": [
    {{
      ""severity"": ""high|medium|low"",
      ""line"": number,
      ""issue"": ""description"",
      ""fix"": ""suggested fix""
    }}
  ],
  ""overallScore"": number (1-10)
}}";
}
