using StatusEngineApi.Domain.Entities;

namespace StatusEngineApi.Domain.Repositories
{
    public interface IDocumentRepository
    {
        Task Save(Document document);
        Task<List<Document>> GetByProtocolo(string protocolo);
    }
}
