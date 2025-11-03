using Core.Entities;

namespace Core.Interfaces;

public interface IDocumentRepository
{
    public Task<List<Document>> GetDocumentsAsync(Guid talentId);
    public Task<Document?> GetDocumentByIdAsync(Guid talentId, Guid documentId);
}