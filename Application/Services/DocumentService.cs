using Core.Entities;
using Core.Interfaces;

namespace Application.Services;

public class DocumentService
{
    private readonly IDocumentRepository _documentRepository;
    
    public DocumentService(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public Task<List<Document>> GetDocumentsAsync(Guid  talentId)
    {
        return _documentRepository.GetDocumentsAsync(talentId);
    }

    public Task<Document?> GetDocumentByIdAsync(Guid talentId, Guid documentId)
    {
        return _documentRepository.GetDocumentByIdAsync(talentId, documentId);
    }
}