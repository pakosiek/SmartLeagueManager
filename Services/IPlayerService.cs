using SmartLeagueManager.Models;

namespace SmartLeagueManager.Services
{
    public interface IPlayerService
    {
        Task<IEnumerable<PlayerDto>> GetAllAsync();
        Task<Guid> CreateAsync(CreatePlayerDto dto);
    }
}
