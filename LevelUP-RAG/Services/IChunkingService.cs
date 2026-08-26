using LevelUP_RAG.Models;

namespace LevelUP_RAG.Services
{
    public interface IChunkingService
    {
        public Document CreateDocumentWithChunk(Document document);
    }

    public class ChunkingService : IChunkingService
    {
        private readonly int _chunkSize;
        private readonly int _overlap;

        public ChunkingService(int chunkSize = 100, int overlap = 20)
        {
            if (overlap >= chunkSize)  throw new ArgumentException("Overlap must be smaller than chunk size.");

            if (overlap < 0) throw new ArgumentException("Overlap cannot be negative.");

            if (chunkSize <= 0) throw new ArgumentException("Chunk size must be greater than zero.");

            _chunkSize = chunkSize;
            _overlap = overlap;
        }

        public Document CreateDocumentWithChunk(Document document)
        {
            var chunks = new List<DocumentChunk>();
            var start = 0;
            var chunkIndex = 1;
            var step = _chunkSize - _overlap;

            while (start < document.DocumentContent.Length)
            {
                var length = Math.Min( _chunkSize, document.DocumentContent.Length - start);

                chunks.Add(new DocumentChunk
                {
                    ChunkId = Guid.NewGuid().ToString(),
                    ChunkIndex = chunkIndex,
                    DocumentId = document.DocumentId,
                    DocumentName = document.DocumentName,
                    Department = document.Department,
                    Category = document.Category,
                    Topic = document.Topic,
                    Source = document.Source,
                    Language = document.Language,
                    Version = document.Version,
                    Content = document.DocumentContent.Substring(start, length)
                });

                chunkIndex++;
                start += step;
            }
            document.Chunks = chunks;

            return document;
        }
    }
}
