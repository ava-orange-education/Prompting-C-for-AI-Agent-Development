# Prompt Template Library — Quick Reference

> From **Chapter 8: Transferable Learning Framework**
> *Prompt to C#: Master Prompt Engineering and AI Agent Development with C#*

---

## Category 1: First Contact (Steps 1 & 2)

### Template 1.1: The Mental Model Prompt
```
I am a C# developer with [X] years of experience. I have never used [TECHNOLOGY].

Explain [TECHNOLOGY] in 5 bullet points:
1. What it is (one sentence)
2. What problem it solves (practical, not theoretical)
3. Where it fits in a real-world C# application
4. One analogy to something I already know from .NET
5. One reason I should learn it NOW

Do not give me history or theory. Only practical context.
```

### Template 1.2: The Blind Setup Prompt
```
I am a beginner with [TECHNOLOGY]. I am on [Windows/Mac/Linux].

Guide me step-by-step to:
1. Install [TECHNOLOGY] and all dependencies
2. Create a minimal project
3. Verify the setup with a "hello world" equivalent
4. Show me the expected output so I know it worked

Use exact commands I can copy-paste. Do not explain why, just make it work.
```

### Template 1.3: The "What Do I Need?" Prompt
```
I am about to start learning [TECHNOLOGY] for use in C#/.NET projects.

List ONLY the NuGet packages, tools, and accounts I need. 
For each, tell me:
- Name
- One-line purpose
- Install command
- Whether it's free or paid

Do not include optional or "nice to have" items.
```

---

## Category 2: Building & Understanding (Steps 3 & 4)

### Template 2.1: The First Real Output Prompt
```
Generate a minimal but real C# application using [TECHNOLOGY] that does [SPECIFIC TASK].

Requirements:
- It must be runnable with a single "dotnet run" command
- Include all necessary using statements and NuGet references
- Show me what the console output should look like
- Explain ONLY what I need to know to modify it

Do not generate a toy example. Make it useful.
```

### Template 2.2: The "Why Does This Work?" Prompt
```
I have this working C# code using [TECHNOLOGY]:

[PASTE CODE HERE]

Explain:
1. Why does line [X] work? What happens under the hood?
2. What would break if I removed line [Y]?
3. What is the most important concept in this code?
4. What can I safely change without breaking anything?

Add inline comments to the code explaining each important section.
```

### Template 2.3: The Comparison Prompt
```
I am choosing between [TECHNOLOGY A] and [TECHNOLOGY B] for my C# project.

Create a comparison table with these columns:
- Feature
- [Technology A]
- [Technology B]
- Which is better for [MY USE CASE]

Include: learning curve, performance, community size, .NET support, 
cost, and production readiness.

End with a clear recommendation for my specific situation: [DESCRIBE SITUATION].
```

---

## Category 3: Building a Mini Project (Step 5)

### Template 3.1: The Architect Prompt
```
I want to build a [PROJECT DESCRIPTION] using [TECHNOLOGY] in C#.

Act as a solution architect and provide:
1. System architecture (text-based diagram)
2. Folder structure for the .NET solution
3. Key NuGet packages needed
4. The 5 most important classes/interfaces I need to create
5. The order I should implement them (dependencies first)

Do not write the code yet. Just the blueprint.
```

### Template 3.2: The Pair Programmer Prompt
```
We are building [PROJECT] together. Here is the architecture we agreed on:

[PASTE ARCHITECTURE FROM 3.1]

Now implement [SPECIFIC COMPONENT]. Requirements:
- Production-quality C# with error handling
- XML documentation on public methods
- Follow SOLID principles
- Include structured logging with ILogger

Show me the complete file content, not snippets.
```

---

## Category 4: Debugging & Professional Growth (Steps 6 & 7)

### Template 4.1: The Senior Engineer Review Prompt
```
Review this C# code as a principal engineer. Focus on:
1. Bugs and logic errors
2. Security vulnerabilities
3. Performance bottlenecks
4. Error handling gaps
5. SOLID violations

For each issue:
- Explain WHY it matters in production
- Show the fixed code
- Rate severity: LOW / MEDIUM / HIGH / CRITICAL

[PASTE CODE HERE]
```

### Template 4.2: The "What Breaks at Scale?" Prompt
```
I have built a [SYSTEM DESCRIPTION] using [TECHNOLOGY].

It currently handles [CURRENT LOAD]. I need it to handle [TARGET LOAD].

Tell me:
1. What are the three most likely bottlenecks?
2. What will fail first?
3. What is the cheapest fix for each bottleneck?
4. Show me the architecture changes needed (text diagram)

Be specific to my technology stack. No generic advice.
```

### Template 4.3: The Framework Evaluator Prompt
```
I am evaluating [NEW FRAMEWORK] for production use in my C# team.

Assess it against these criteria (score 1-5 each):
1. Maturity (how long in production? who uses it?)
2. .NET support quality (native SDK? maintained? docs?)
3. Community (GitHub stars, Stack Overflow activity, Discord/Slack)
4. Vendor lock-in risk
5. Learning curve for a team of [X] C# developers
6. Migration path from our current approach: [CURRENT APPROACH]

Provide evidence for each score. End with: ADOPT / TRIAL / HOLD / AVOID.
```

---

## Category 5: Extracting Reusable Patterns (Step 8)

### Template 5.1: The Knowledge Extraction Prompt
```
I just finished learning [TECHNOLOGY] by building [PROJECT].

Help me extract reusable knowledge:
1. What are the 3 most important patterns I should remember?
2. What are the 3 most common mistakes beginners make?
3. What is the one thing I should do differently next time?
4. Create a one-page "cheat sheet" I can reference in 6 months

Format as a concise reference card, not a tutorial.
```
