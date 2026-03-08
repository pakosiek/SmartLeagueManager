using SmartLeagueManager.Models;

namespace SmartLeagueManager.Services
{
    public interface ILeagueService
    {
        Task<IEnumerable<StandingsDto>> GetStandingsAsync();
    }
}
