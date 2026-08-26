using System.Runtime.CompilerServices;
using System.Text;
using LevelUP_RAG.Models;
using LevelUP_RAG.Services;

//better to use proper reranking models
//like monoT5 or cross-encoder models for reranking,
//but for simplicity, we can use LLM-based reranking here.
public interface IRerankingService
{
    Task<List<SearchResult>> RerankAsync( string question, IEnumerable<SearchResult> candidates, int topN, CancellationToken cancellationToken = default);

}


public sealed class LlmReranking : IRerankingService
{
    private readonly IChatService _chatService;

    public LlmReranking(IChatService chatService)
    {
        _chatService = chatService;
    }

    public async Task<List<SearchResult>> RerankAsync(string question, IEnumerable<SearchResult> candidates, int topN, CancellationToken cancellationToken = default)
    {
     
        var results = candidates.ToList();

        if(results.Count <= topN)
            return results;
        
        var chunks = new StringBuilder();

        for (var i = 0; i < results.Count; i++)
        {
            chunks.AppendLine($"ID: {i}");
            chunks.AppendLine(results[i].Text);
            chunks.AppendLine("---");
        }

        var prompt = $"""
                      You are a document relevance ranking system.

                      Question:
                      {question}

                      Rank the following document chunks by how useful they
                      are for answering the question.

                      Return ONLY the IDs in descending order of relevance.

                      Example:
                      3, 1, 7, 2

                      Documents:
                      {chunks}
                      """;


       var response = await _chatService.GenerateResponseAsync(prompt, cancellationToken);
        
       var Ids =ParseIds(response);

       var rerankedResults = Ids.Where(id => id >= 0 && id < results.Count)
                                                .Select(id => results[id])
                                                .Take(topN)
                                                .ToList();
       return rerankedResults;

    }

    private static List<int> ParseIds(string response)
    {
        return response
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x =>
            {
                return int.TryParse(
                    x.Trim(),
                    out var id)
                    ? id
                    : -1;
            })
            .Where(x => x >= 0)
            .ToList();
    }

}