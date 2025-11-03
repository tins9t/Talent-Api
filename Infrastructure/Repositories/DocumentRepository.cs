using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _dbContext;

    public DocumentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    public Task<List<Document>> GetDocumentsAsync(Guid talentId)
    {
        return _dbContext.Documents
            .Where(d => d.TalentId == talentId)
            .ToListAsync();
    }

    public Task<Document?> GetDocumentByIdAsync(Guid talentId, Guid documentId)
    {
        return _dbContext.Documents
            .FirstOrDefaultAsync(d => d.TalentId == talentId && d.Id == documentId);
    }
}