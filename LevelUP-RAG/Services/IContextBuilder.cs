using LevelUP_RAG.Models;
using System.Text;


public interface IContextBuilder
{
    string Build(IEnumerable<SearchResult> results);
}


public sealed class ContextBuilder : IContextBuilder
{
    public string Build(IEnumerable<SearchResult> results)
    {
        var context = new StringBuilder();

        foreach (var result in results)
        {
            context.AppendLine($"Document: {result.DocumentName}");
            context.AppendLine($"Category: {result.Category}");
            context.AppendLine($"Topic: {result.Topic}");
            context.AppendLine($"Source: {result.Source}");
            context.AppendLine($"Chunk: {result.ChunkIndex}");
            context.AppendLine($"Relevance Score: {result.Score:F3}");
            context.AppendLine("Content:");
            context.AppendLine(result.Text);
            context.AppendLine();
            context.AppendLine("---");
            context.AppendLine();
        }

        return context.ToString();
    }
}