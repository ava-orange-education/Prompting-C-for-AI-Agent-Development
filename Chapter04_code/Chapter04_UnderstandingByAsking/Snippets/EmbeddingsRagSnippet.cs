using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel;

namespace Chapter04_Understanding.Snippets;

// Mirrors the "Vector Embeddings and Retrieval-Augmented Generation" section.
// It shows cosine similarity by hand and a minimal retrieve-then-generate flow,
// using the modern Microsoft.Extensions.AI embedding abstraction.
public static class EmbeddingsRagSnippet
{
    // Cosine similarity measures the angle between two vectors, ignoring their
    // length, so it captures similarity of meaning rather than raw magnitude.
    public static float CosineSimilarity(float[] a, float[] b)
    {
        float dot = 0, magA = 0, magB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];      // how much the vectors align
            magA += a[i] * a[i];     // squared length of a
            magB += b[i] * b[i];     // squared length of b
        }
        return dot / (MathF.Sqrt(magA) * MathF.Sqrt(magB));
    }

    // Retrieve the closest passages to the question, then ground the model on them.
    public static async Task<string> AnswerWithRagAsync(
        Kernel kernel,
        IEmbeddingGenerator<string, Embedding<float>> embeddings,
        IReadOnlyList<string> passages,
        string question)
    {
        // Embed every passage once (in a real app this is done ahead of time).
        var stored = new List<(string Text, float[] Vector)>();
        foreach (var passage in passages)
        {
            var embedded = await embeddings.GenerateAsync(new[] { passage });
            stored.Add((passage, embedded[0].Vector.ToArray()));
        }

        // Embed the question with the same model used for the passages.
        var queryEmbedded = await embeddings.GenerateAsync(new[] { question });
        var queryVector = queryEmbedded[0].Vector.ToArray();

        // Rank stored passages by similarity and keep the closest few.
        var topPassages = stored
            .OrderByDescending(p => CosineSimilarity(queryVector, p.Vector))
            .Take(3)
            .Select(p => p.Text);

        // Ground the model by placing the retrieved passages into the prompt.
        var grounded = $"""
            Answer using ONLY the context below. If the answer is not present, say so.

            Context:
            {string.Join("\n---\n", topPassages)}

            Question: {question}
            """;

        var answer = await kernel.InvokePromptAsync(grounded);
        return answer.ToString();
    }
}
