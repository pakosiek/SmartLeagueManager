using SmartLeagueManager.Models;

namespace SmartLeagueManager.Services
{
    public interface IMatchService
    {
        Task<Guid> CreateMatchAsync(CreateMatchDto dto);
    }
}
