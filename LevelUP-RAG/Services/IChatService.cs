using LevelUP_RAG.Models;
using System.Net.Http.Json;

namespace LevelUP_RAG.Services
{
    public interface IChatService
    {
        Task<string> GenerateResponseAsync(string prompt, CancellationToken cancellationToken = default);
    }

    public class OllamaChatService : IChatService
    {
        private readonly HttpClient _httpClient;
        public OllamaChatService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> GenerateResponseAsync(string prompt, CancellationToken cancellationToken = default)
        {
            try
            {
                var request = new
                {
                    model = "qwen3:8b",
                    messages = new[]
                               {
                                    new
                                    {
                                        role = "user",
                                        content = prompt
                                    }
                                },
                    stream = false
                };
                var response = await _httpClient.PostAsJsonAsync("api/chat", request, cancellationToken);

                response.EnsureSuccessStatusCode();

                var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken: cancellationToken);

                return result?.Message.Content ?? string.Empty;
            } 
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GenerateResponseAsync: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw;
            }
           
        }
    }
}
