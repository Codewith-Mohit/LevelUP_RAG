using System.Text.Json.Serialization;

namespace LevelUP_RAG.Models
{
    public class Document
    {
        public string DocumentId { get; set; } = Guid.NewGuid().ToString();

        public string DocumentName { get; set; } = string.Empty;

        public string DocumentContent { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Topic { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;

        public string? Department { get; set; }

        public string? Language { get; set; }

        public string? Version { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<string> Tags { get; set; } = [];

        public List<DocumentChunk> Chunks { get; set; } = [];
    }

    public class DocumentChunk
    {
        public string ChunkId { get; set; } = Guid.NewGuid().ToString();

        public string DocumentId { get; set; } = string.Empty;

        public int ChunkIndex { get; set; }

        public string Content { get; set; } = string.Empty;

        public string DocumentName { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Topic { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;

        public string? Department { get; set; }

        public string? Language { get; set; }

        public string? Version { get; set; }
    }

    public sealed class EmbeddingResponse
    {
        public List<float[]> Embeddings { get; set; } = new ();

    }

    public sealed class SearchResult
    {
        public string DocumentId { get; set; } = string.Empty;
        public string ChunkId { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public double Score { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public int ChunkIndex { get; set; }
    }

    public sealed class QdrantSearchResponse
    {
        public List<QdrantSearchResult> Result { get; set; } = [];
    }

    public sealed class QdrantSearchResult
    {
        public string Id { get; set; } = string.Empty;

        public double Score { get; set; }

        public QdrantPayload Payload { get; set; } = new();
    }

    

    public sealed class QdrantPayload
    {
        [JsonPropertyName("document_id")]
        public string DocumentId { get; set; } = string.Empty;

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;

        [JsonPropertyName("document_name")]
        public string DocumentName { get; set; } = string.Empty;

        [JsonPropertyName("category")]
        public string Category { get; set; } = string.Empty;

        [JsonPropertyName("topic")]
        public string Topic { get; set; } = string.Empty;

        [JsonPropertyName("source")]
        public string Source { get; set; } = string.Empty;

        [JsonPropertyName("chunk_index")]
        public int ChunkIndex { get; set; }

        [JsonPropertyName("department")]
        public string? Department { get; set; }

        [JsonPropertyName("language")]
        public string? Language { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }
    }

    public sealed class OllamaChatResponse
    {
        public OllamaMessage Message { get; set; } = new();
    }

    public sealed class OllamaMessage
    {
        public string Role { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
    }
}
