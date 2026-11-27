namespace PromptEngineering.Templates.Testing;
using PromptEngineering.Templates;

public class UnitTestGenerationTemplate : PromptTemplate
{
    protected override string SystemMessage =>
        @"You are an expert at writing xUnit tests for C# code.

Follow these conventions:
- Use Arrange/Act/Assert pattern
- Clear test method names describing what is tested
- Use [Theory] with [InlineData] for multiple test cases
- Test both happy path and edge cases";

    protected override string UserMessageTemplate =>
        @"Generate xUnit tests for this C# method:

```csharp
{method}
```

Class to test: {className}

Generate at least 3 test methods. Return only the complete test class code.";
}
