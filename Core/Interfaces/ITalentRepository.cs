using Core.Entities;

namespace Core.Interfaces;

public interface ITalentRepository
{
    public Task<List<Talent>> GetTalentsAsync();
    public Task<Talent?> GetTalentByIdAsync(Guid id);
}