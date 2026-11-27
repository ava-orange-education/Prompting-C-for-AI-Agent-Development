using System;
using System.Threading.Tasks;
using Microsoft.SemanticKernel;

namespace Chapter07_ThinkingLikeAProfessional
{
    public class CodeGenResult
    {
        public string SourceCode { get; set; } = "";
        public string TestCode { get; set; } = "";
        public int Attempts { get; set; }
        public bool Success { get; set; }
    }

    public class TestRunResult
    {
        public bool AllPassed { get; set; }
        public string FailureSummary { get; set; } = "";
    }

    public class CodeGenPipeline
    {
        private readonly Kernel _kernel;
        private const int MaxAttempts = 3;

        public CodeGenPipeline(Kernel kernel)
        {
            _kernel = kernel;
        }

        public async Task<CodeGenResult> Execute(string naturalLanguageRequest)
        {
            string? errors = null;

            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                Console.WriteLine($"Attempt {attempt} of {MaxAttempts}");

                var code = await GenerateCode(naturalLanguageRequest, errors);
                Console.WriteLine($"Generated code:\n{code}");

                var guardrailResult = CodeGuardrail.Validate(code);
                if (!guardrailResult.IsValid)
                {
                    errors = string.Join("\n", guardrailResult.Errors);
                    Console.WriteLine($"Roslyn validation failed:\n{errors}");
                    continue;
                }

                var testCode = await GenerateTests(code);
                Console.WriteLine($"Generated tests:\n{testCode}");

                var testGuardrail = CodeGuardrail.Validate(testCode);
                if (!testGuardrail.IsValid)
                {
                    errors = $"Test code errors:\n{string.Join("\n", testGuardrail.Errors)}";
                    Console.WriteLine($"Test validation failed:\n{errors}");
                    continue;
                }

                var testResult = await RunTests(code, testCode);
                if (testResult.AllPassed)
                {
                    Console.WriteLine($"✅ All tests passed on attempt {attempt}!");
                    return new CodeGenResult
                    {
                        SourceCode = code,
                        TestCode = testCode,
                        Attempts = attempt,
                        Success = true
                    };
                }

                errors = $"Test failures:\n{testResult.FailureSummary}";
                Console.WriteLine($"Tests failed:\n{errors}");
            }

            return new CodeGenResult { Success = false, Attempts = MaxAttempts };
        }

        private async Task<string> GenerateCode(string request, string? previousErrors = null)
        {
            // Placeholder: Call _kernel to generate code using the prompt approach defined
            return "public class Default {}";
        }

        private async Task<string> GenerateTests(string sourceCode)
        {
            // Placeholder: Call _kernel to generate tests
            return "public class DefaultTests {}";
        }

        private async Task<TestRunResult> RunTests(string sourceCode, string testCode)
        {
            // Placeholder: Roslyn compilation & execution simulation 
            return new TestRunResult { AllPassed = true };
        }
    }
}
