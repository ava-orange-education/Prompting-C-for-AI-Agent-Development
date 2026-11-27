using Microsoft.Extensions.AI;

namespace CustomerSupportAgent.Rag;

// A tiny, self-contained vector store: it embeds text chunks, keeps them in
// memory, and returns the closest chunks to a question by cosine similarity.
// In production this would be swapped for a persistent store such as Qdrant,
// but the ingest-then-search interface would stay identical.
public class InMemoryKnowledgeBase(IEmbeddingGenerator<string, Embedding<float>> embeddings)
{
    private readonly List<(string Text, float[] Vector)> _chunks = new();
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddings = embeddings;

    // Embed each chunk once, ahead of time; retrieval quality is decided here.
    public async Task IngestAsync(IEnumerable<string> chunks)
    {
        foreach (var chunk in chunks)
        {
            var embedded = await _embeddings.GenerateAsync(new[] { chunk });
            _chunks.Add((chunk, embedded[0].Vector.ToArray()));
        }
    }

    // Return up to topK chunks whose similarity clears minScore. The threshold
    // lets the agent stay silent when nothing relevant is stored.
    public async Task<IReadOnlyList<string>> SearchAsync(
        string question, int topK = 3, float minScore = 0.30f)
    {
        var embedded = await _embeddings.GenerateAsync(new[] { question });
        var query = embedded[0].Vector.ToArray();

        return _chunks
            .Select(c => (c.Text, Score: CosineSimilarity(query, c.Vector)))
            .Where(c => c.Score >= minScore)
            .OrderByDescending(c => c.Score)
            .Take(topK)
            .Select(c => c.Text)
            .ToList();
    }

    // Cosine similarity: the angle between two vectors, ignoring their length.
    private static float CosineSimilarity(float[] a, float[] b)
    {
        float dot = 0, magA = 0, magB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            magA += a[i] * a[i];
            magB += b[i] * b[i];
        }
        return dot / (MathF.Sqrt(magA) * MathF.Sqrt(magB));
    }
}
