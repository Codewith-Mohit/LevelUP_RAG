using System.IO.Enumeration;
using LevelUP_RAG.Models;

namespace LevelUP_RAG.Services
{
    public interface IDocumentLoader
    {
        Task<List<Document>> LoadAsync(string directory);
    }

    public class DocumentLoader : IDocumentLoader
    {
        public async Task<List<Document>> LoadAsync(string directory)
        {

            var documents = new List<Document>();

            var files = Directory.GetFiles(directory);

            foreach (var file in files)
            {
                var content = await File.ReadAllTextAsync(file);


                var filename = Path.GetFileName(file);

                var documentInfo = new Document
                {
                    DocumentName = Path.GetFileName(file),
                    DocumentContent = content,
                    DocumentId = Guid.NewGuid().ToString(),
                    CreatedAt = DateTime.UtcNow
                };

                switch (filename)
                {
                    case "Azure.md":
                         documentInfo.Department = "Cloud";
                         documentInfo.Category = "Cloud Services";
                         documentInfo.Language = "en";
                         documentInfo.Source = "Cloud documentation";
                        break;
                    case "Terraform.md":
                        documentInfo.Department = "Infrastructure";
                        documentInfo.Category = "Infrastructure as Code";
                        documentInfo.Language = "en";
                        documentInfo.Source = "Cloud documentation";
                        break;
                    case "Docker.md":
                        documentInfo.Department = "Containerization";
                        documentInfo.Category = "Containerization";
                        documentInfo.Language = "en";
                        documentInfo.Source = "Docker";
                        break;
                    case "K8s.md":
                        documentInfo.Department = "Containerization";
                        documentInfo.Category = "Kubernetes";
                        documentInfo.Language = "en";
                        documentInfo.Source = "Kubernetes";
                        break;
                    default:
                        documentInfo.Department = "General";
                        documentInfo.Category = "General";
                        documentInfo.Language = "en";
                        documentInfo.Source = "General";
                        break;
                }

                documents.Add(documentInfo);
            }

            return documents;
        }
    }


}
