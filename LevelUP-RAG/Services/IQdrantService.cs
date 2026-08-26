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
            int limit = 10,
            double? scoreThreshold = 0.5,
            SearchFilter? filter = null,
            CancellationToken cancellationToken = default);

        Task UpsertBatchAsync(
            IEnumerable<(DocumentChunk Chunk, float[] Vector)> items,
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

        public async Task<List<SearchResult>> SearchAsync(
            float[] queryVector,
            int limit = 10,
            double? scoreThreshold = 0.5,
            SearchFilter? filter = null,
            CancellationToken cancellationToken = default)
        {
            var request = new
            {
                vector = queryVector,
                limit,
                with_payload = true,
                score_threshold = scoreThreshold,
                filter = BuildFilter(filter)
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

        public async Task UpsertBatchAsync(
            IEnumerable<(DocumentChunk Chunk, float[] Vector)> items,
            CancellationToken cancellationToken = default)
        {
            var points = items.Select(item => new
            {
                id = item.Chunk.ChunkId,

                vector = item.Vector,

                payload = new
                {
                    text = item.Chunk.Content,
                    document_id = item.Chunk.DocumentId,
                    document_name = item.Chunk.DocumentName,
                    category = item.Chunk.Category,
                    topic = item.Chunk.Topic,
                    source = item.Chunk.Source,
                    chunk_index = item.Chunk.ChunkIndex,
                    department = item.Chunk.Department,
                    language = item.Chunk.Language,
                    version = item.Chunk.Version
                }
            }).ToArray();

            var request = new
            {
                points
            };

            var response =
                await _httpClient.PutAsJsonAsync(
                    "/collections/company_documents/points",
                    request,
                    cancellationToken);

            response.EnsureSuccessStatusCode();
        }

        private static object? BuildFilter(SearchFilter? filter)
        {
            if (filter == null)
                return null;

            var conditions = new List<object>();

            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                conditions.Add(new
                {
                    key = "category",
                    match = new
                    {
                        value = filter.Category
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(filter.Topic))
            {
                conditions.Add(new
                {
                    key = "topic",
                    match = new
                    {
                        value = filter.Topic
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(filter.Department))
            {
                conditions.Add(new
                {
                    key = "department",
                    match = new
                    {
                        value = filter.Department
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(filter.Language))
            {
                conditions.Add(new
                {
                    key = "language",
                    match = new
                    {
                        value = filter.Language
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(filter.Source))
            {
                conditions.Add(new
                {
                    key = "source",
                    match = new
                    {
                        value = filter.Source
                    }
                });
            }

            if (!string.IsNullOrWhiteSpace(filter.DocumentId))
            {
                conditions.Add(new
                {
                    key = "document_id",
                    match = new
                    {
                        value = filter.DocumentId
                    }
                });
            }

            if (conditions.Count == 0)
                return null;

            return new
            {
                must = conditions
            };
        }
    }
}
