using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Chapter07_ThinkingLikeAProfessional
{
    public class GuardrailResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    public class CodeGuardrail
    {
        private static readonly HashSet<string> BlockedApis = new()
        {
            "File.Delete", "File.WriteAllText", "Directory.Delete",
            "Process.Start", "Process.Kill",
            "Environment.Exit",
            "Assembly.Load", "Assembly.LoadFrom"
        };

        public static GuardrailResult Validate(string generatedCode)
        {
            var syntaxTree = CSharpSyntaxTree.ParseText(generatedCode);

            var compilation = CSharpCompilation.Create("GuardrailCheck")
                .AddSyntaxTrees(syntaxTree)
                .AddReferences(MetadataReference.CreateFromFile(typeof(object).Assembly.Location));

            var diagnostics = compilation.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .ToList();

            if (diagnostics.Any())
            {
                return new GuardrailResult
                {
                    IsValid = false,
                    Errors = diagnostics.Select(d => d.GetMessage()).ToList()
                };
            }

            var root = syntaxTree.GetRoot();
            var invocations = root.DescendantNodes()
                .OfType<Microsoft.CodeAnalysis.CSharp.Syntax.InvocationExpressionSyntax>();

            foreach (var invocation in invocations)
            {
                var methodName = invocation.Expression.ToString();
                if (BlockedApis.Any(blocked => methodName.Contains(blocked)))
                {
                    return new GuardrailResult
                    {
                        IsValid = false,
                        Errors = new List<string>
                        {
                            $"SECURITY: Blocked API call detected: {methodName}"
                        }
                    };
                }
            }

            return new GuardrailResult { IsValid = true };
        }
    }
}
