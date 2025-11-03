using Core.Entities;
using Core.Interfaces;

namespace Application.Services;

public class TalentService
{
    private readonly ITalentRepository  _talentRepository;

    public TalentService(ITalentRepository talentRepository)
    {
        _talentRepository = talentRepository;
    }

    public Task<List<Talent>> GetTalentsAsync()
    {
        return _talentRepository.GetTalentsAsync();
    }

    public Task<Talent?> GetTalentByIdAsync(Guid id)
    {
        return _talentRepository.GetTalentByIdAsync(id);
    }
}