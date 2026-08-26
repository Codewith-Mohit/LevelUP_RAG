using LevelUP_RAG.Models;
using System.Net.Http.Json;

namespace LevelUP_RAG.Services
{

    public interface IQdrantService
    {
        Task RecreateCollectionAsync(
            int vectorSize,
            CancellationToken cancellationToken = default);

        Task UpsertAsync(
            DocumentChunk documentChunk,
            float[] vector,
            CancellationToken cancellationToken = default);

        Task<List<SearchResult>> SearchAsync(
            float[] queryVector,
            int limit = 5,
            double? scoreThreshold = 0.5,
            CancellationToken cancellationToken = default);
    }

    public class QdrantService : IQdrantService
    {
        private const string CollectionName = "company_documents";
        private readonly HttpClient _httpClient;

        public QdrantService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task RecreateCollectionAsync( int vectorSize, CancellationToken cancellationToken = default)
        {
            var deleteResponse = await _httpClient.DeleteAsync($"/collections/{CollectionName}", cancellationToken);

            // 404 is fine if the collection doesn't exist yet.
            if (!deleteResponse.IsSuccessStatusCode && deleteResponse.StatusCode != System.Net.HttpStatusCode.NotFound)
                deleteResponse.EnsureSuccessStatusCode();
            
            var request = new
            {
                vectors = new
                {
                    size = vectorSize,
                    distance = "Cosine"
                }
            };

            var createResponse = await _httpClient.PutAsJsonAsync($"/collections/{CollectionName}", request, cancellationToken);

            createResponse.EnsureSuccessStatusCode();
        }

        public async Task UpsertAsync(DocumentChunk documentChunk, float[] vector, CancellationToken cancellationToken = default)
        {
            var request = new
            {
                points = new[]
                {
                    new
                    {
                        id = documentChunk.ChunkId,
                        vector,
                        payload = new
                        {
                            text = documentChunk.Content,
                            document_id = documentChunk.DocumentId,
                            document_name = documentChunk.DocumentName,
                            category = documentChunk.Category,
                            topic = documentChunk.Topic,
                            source = documentChunk.Source,
                            chunk_index = documentChunk.ChunkIndex,
                            department = documentChunk.Department,
                            language = documentChunk.Language,
                            version = documentChunk.Version
                        }
                    }
                }
            };

            var response = await _httpClient.PutAsJsonAsync($"/collections/{CollectionName}/points", request, cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        public async Task<List<SearchResult>> SearchAsync(float[] queryVector, int limit = 3, double? scoreThreshold = 0.5, CancellationToken cancellationToken = default)
        {
            var request = new
            {
                vector = queryVector,
                limit,
                with_payload = true,
                score_threshold = scoreThreshold
            };

            var response = await _httpClient.PostAsJsonAsync($"/collections/{CollectionName}/points/search", request, cancellationToken);

            response.EnsureSuccessStatusCode();

            var result =
                await response.Content
                    .ReadFromJsonAsync<QdrantSearchResponse>(
                        cancellationToken: cancellationToken);

            if (result?.Result == null)
                return [];

            return result.Result
                .Select(x => new SearchResult
                {
                    DocumentId = x.Payload.DocumentId,
                    ChunkId = x.Id,
                    DocumentName = x.Payload.DocumentName,
                    Text = x.Payload.Text,
                    Score = x.Score,
                    Category = x.Payload.Category,
                    Topic = x.Payload.Topic,
                    Source = x.Payload.Source,
                    ChunkIndex = x.Payload.ChunkIndex
                })
                .ToList();
        }
    }
}
