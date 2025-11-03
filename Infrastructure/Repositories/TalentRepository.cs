using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TalentRepository : ITalentRepository
{
    private readonly AppDbContext _dbContext;

    public TalentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<Talent>> GetTalentsAsync()
    {
        return _dbContext.Talents
            .Include(t => t.Documents)
            .ToListAsync();
    }

    public Task<Talent?> GetTalentByIdAsync(Guid id)
    {
        return _dbContext.Talents
            .FirstOrDefaultAsync(t => t.Id == id);   
    }
}