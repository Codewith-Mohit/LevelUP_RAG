using LevelUP_RAG.Services;
using LevelUP_RAG.Models;

public interface IDocumentIndexingService
{
    Task IndexAsync(
        IEnumerable<Document> documents,
        CancellationToken cancellationToken = default);
}

public sealed class DocumentIndexingService
    : IDocumentIndexingService
{
    private readonly IChunkingService _chunkingService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IQdrantService _qdrantService;

    public DocumentIndexingService(
        IChunkingService chunkingService,
        IEmbeddingService embeddingService,
        IQdrantService qdrantService)
    {
        _chunkingService = chunkingService;
        _embeddingService = embeddingService;
        _qdrantService = qdrantService;
    }

    public async Task IndexAsync(
        IEnumerable<Document> documents,
        CancellationToken cancellationToken = default)
    {
        foreach (var document in documents)
        {
            _chunkingService.CreateDocumentWithChunk(document);
        }

        var chunks = documents
            .SelectMany(d => d.Chunks)
            .ToList();

        const int batchSize = 32;

        for (int i = 0; i < chunks.Count; i += batchSize)
        {
            var batch = chunks
                .Skip(i)
                .Take(batchSize)
                .ToList();

            Console.WriteLine(
                $"Embedding batch " +
                $"{(i / batchSize) + 1} " +
                $"({batch.Count} chunks)");

            var texts =
                batch.Select(x => x.Content);

            var vectors =
                await _embeddingService.GenerateBatchAsync(
                    texts,
                    cancellationToken);

            if (vectors.Count != batch.Count)
            {
                throw new InvalidOperationException(
                    "Embedding count does not match chunk count.");
            }

            var points = batch
                .Select((chunk, index) =>
                    (Chunk: chunk, Vector: vectors[index]));

            await _qdrantService.UpsertBatchAsync(
                points,
                cancellationToken);
        }
    }
}