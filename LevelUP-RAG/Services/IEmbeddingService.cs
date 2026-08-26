using LevelUP_RAG.Models;
using System.Net.Http.Json;

namespace LevelUP_RAG.Services
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateAsync( string text, CancellationToken cancellationToken = default);
    }


    public sealed class  OllamaEmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;

        public OllamaEmbeddingService(HttpClient httpClient)
        {
            _httpClient = httpClient;

        }

        public async Task<float[]> GenerateAsync(string text, CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = "nomic-embed-text",
                input = new[] { text }
            };

            var response = await _httpClient.PostAsJsonAsync("/api/embed", request, cancellationToken);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<EmbeddingResponse>(cancellationToken: cancellationToken);

            return result?.Embeddings.FirstOrDefault() ?? Array.Empty<float>();
        }


    }
}
