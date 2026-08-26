using System.Xml;

namespace LevelUP_RAG.Services
{
    public interface IRagService
    {
        Task<string> AskAsync(string question, CancellationToken cancellationToken = default);
    }

    public sealed class RagService : IRagService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IQdrantService _qdrantService;
        private readonly IChatService _chatService;
        private readonly IContextBuilder _contextBuilder;

        private readonly IRerankingService  _rankingService;

        public RagService(IEmbeddingService embeddingService, IQdrantService qdrantService, IChatService chatService, IContextBuilder contextBuilder, IRerankingService rankingService)
        {
            _embeddingService = embeddingService;
            _qdrantService = qdrantService;
            _chatService = chatService;
            _contextBuilder = contextBuilder;
            _rankingService = rankingService;
        }

        public async Task<string> AskAsync( string question, CancellationToken cancellationToken = default)
        {
            Console.WriteLine("Question embedded..");
            // 1. Convert question into vector
            var queryVector = await _embeddingService.GenerateAsync(question, cancellationToken);


            // 2. Search Qdrant
            Console.WriteLine("Searching relevant chunks from vector db...");
            var candidates = await _qdrantService.SearchAsync(queryVector, limit: 5, scoreThreshold: 0.5, cancellationToken: cancellationToken);

            // 2.1 Rerank search results
            Console.WriteLine("Reranking search results...");
            var searchResults = await _rankingService.RerankAsync(question, candidates, topN: 5, cancellationToken);

            foreach (var result in searchResults)
            {
                Console.WriteLine(
                    $"Chunk: {result.ChunkId} | " +
                    $"Document: {result.DocumentName} | " +
                    $"Index: {result.ChunkIndex} | " +
                    $"Score: {result.Score:F4}");
            }
            Console.WriteLine(
                $"Retrieved {searchResults.Count} chunks.");

            // 3. No relevant information found
            if (searchResults.Count == 0)
                return "I don't have enough information to answer that question.";


            // 4. Build context from retrieved chunks
            Console.WriteLine("Generating context for LLM ..");
            var context = _contextBuilder.Build(searchResults);

            // 5. Build prompt
            Console.WriteLine("Creating prompt...");
            var prompt = BuildPrompt(question, context);

            Console.WriteLine( "\n ************************************" 
                               + prompt + 
                               "\n ************************************");

            // 6. Send context + question to LLM
            Console.WriteLine("passing Question & context for response generation...");
            var answer = await _chatService.GenerateResponseAsync(prompt, cancellationToken);

            return answer;
        }

        private static string BuildPrompt(string question, string context)
        {
            return $"""
                    You are an AI assistant answering questions
                    using company documentation.

                    Rules:

                    1. Use ONLY the information provided in the context.
                    2. Do not use your own knowledge.
                    3. Do not invent or assume information.
                    4. If the answer cannot be found in the context,
                       say that you don't have enough information.
                    5. Give a concise and clear answer.

                    CONTEXT
                    =======

                    {context}

                    =======

                    QUESTION
                    =======

                    {question}

                    =======

                    ANSWER:
                    """;
        }
    }
}
