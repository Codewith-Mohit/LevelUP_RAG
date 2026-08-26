using LevelUP_RAG.Models;
using LevelUP_RAG.Services;


var loader = new DocumentLoader();

var baseDir = AppDomain.CurrentDomain.BaseDirectory;
var docsPath = Path.Combine(baseDir, "..", "..", "..", "Documents");
var documents = await loader.LoadAsync(docsPath);

//confirming document list
foreach (var document in documents)
{

    Console.WriteLine( document.DocumentId + " " + document.DocumentName + ":" + document.DocumentContent.Length);
}
    

IEmbeddingService embeddingService = new OllamaEmbeddingService(new HttpClient { BaseAddress = new Uri("http://localhost:11434") });
IQdrantService qdrantService = new QdrantService(new HttpClient { BaseAddress = new Uri("http://localhost:6333") });
IChatService chatService = new OllamaChatService(new HttpClient { BaseAddress = new Uri("http://localhost:11434") });
IContextBuilder contextBuilder = new ContextBuilder();
IRerankingService rerankingService = new LlmReranking(chatService);
IRagService ragService = new RagService(embeddingService, qdrantService, chatService, contextBuilder, rerankingService);
IChunkingService chunkingService = new ChunkingService(chunkSize: 750, overlap: 75);

await qdrantService.RecreateCollectionAsync(768);
var documentlist = new List<Document>();

foreach (var document in documents)
{
    documentlist.Add(chunkingService.CreateDocumentWithChunk(document));
}

//Indexing documents into Qdrant
foreach (var document in documentlist)
{
    foreach (var documentChunk in document.Chunks)
    {
        var vector = await embeddingService.GenerateAsync(documentChunk.Content);
        await qdrantService.UpsertAsync(documentChunk, vector);
    }
    Console.WriteLine($"Chunks written in Qdrant for document : {document.DocumentId} : {document.DocumentName}");
}

Console.WriteLine("Enter your question:");

while (true)
{
    Console.WriteLine();
    Console.Write("Ask a question (or type 'exit'): ");

    var question = Console.ReadLine();

    if (string.Equals( question, "exit", StringComparison.OrdinalIgnoreCase)) 
        break; 

    if (string.IsNullOrWhiteSpace(question))
        continue;

    var answer = await ragService.AskAsync(question);


    Console.WriteLine();
    Console.WriteLine("Answer:");
    Console.WriteLine(answer);
}