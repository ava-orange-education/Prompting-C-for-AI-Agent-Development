using PromptEngineering.Techniques;
using PromptEngineering.StructuredOutput;
using PromptEngineering.Templates.CodeAnalysis;
using PromptEngineering.Templates.Testing;
using PromptEngineering.Templates.Classification;
using System.Text.Json;

// Simple demonstration of Chapter 3 concepts

Console.WriteLine("--- Chapter 3: Prompt Engineering Playground ---");

// 1. Techniques
Console.WriteLine(ZeroShotExamples.ClassificationPrompt.Replace("{quote}", "Thinking is hard."));
Console.WriteLine(FewShotExamples.EntityExtractionPrompt.Replace("{input}", "Batman is Bruce Wayne."));

// 2. Structured Output
var jsonPrompt = JsonGenerationPrompt.Create<UserInfo>("Extract user", "My name is Alice");
Console.WriteLine("JSON Prompt generated:");
Console.WriteLine(jsonPrompt);

// 3. Templates
var codeTemplate = new CodeReviewTemplate();
var messages = codeTemplate.Build(("code", "public void Foo() { }"));

Console.WriteLine($"\nSystem Message: {messages[0].Content[0].Text}");
Console.WriteLine($"User Message: {messages[1].Content[0].Text}");

Console.WriteLine("\nCode structure compilation successful.");
