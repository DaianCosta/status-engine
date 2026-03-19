

using StatusEngineApi.Domain.Entities;
using StatusEngineApi.Domain.Repositories;

namespace StatusEngineApi.Infrastructure
{
    public class DocumentRepository : IDocumentRepository
    {
        private readonly List<Document> _db = new()
    {
        new Document
        {
            Id = "doc1",
            Protocolo = "ABC123",
            Tipo = "RG",
            Status = DocumentStatus.Aprovado,
            DataEnvio = DateTime.UtcNow.AddDays(-2)
        },
        new Document
        {
            Id = "doc2",
            Protocolo = "ABC123",
            Tipo = "Nota Fiscal",
            Status = DocumentStatus.Aprovado,
            DataEnvio = DateTime.UtcNow.AddDays(-1)
        },
        new Document
        {
            Id = "doc3",
            Protocolo = "RECUSADO1",
            Tipo = "CNH",
            Status = DocumentStatus.Rejeitado,
            DataEnvio = DateTime.UtcNow.AddDays(-3)
        }
    };

        public Task<List<Document>> GetByProtocolo(string protocolo)
        {
            var result = _db.Where(x => x.Protocolo == protocolo).ToList();

            return Task.FromResult(result);
        }

        public Task Save(Document document)
        {
            _db.Add(document);
            return Task.CompletedTask;
        }
    }
}
