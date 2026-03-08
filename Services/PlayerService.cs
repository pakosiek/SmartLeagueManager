using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Data;
using SmartLeagueManager.Entities;
using SmartLeagueManager.Models;
using System.Xml;

namespace SmartLeagueManager.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly AppDbContext _context;

        public PlayerService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<PlayerDto>> GetAllAsync()
        {
            var players = await _context.Players
                .Include(p => p.Team)
                .Select(p => new PlayerDto
                {
                    Id = p.Id,
                    FullName = $"{p.FirstName} {p.LastName}",
                    TeamName = p.Team != null ? p.Team.Name : "No team"
                })
                .ToListAsync();
            return players;
        }
        public async Task<Guid> CreateAsync(CreatePlayerDto dto)
        {
            var teamExists = await _context.Teams.AnyAsync(t => t.Id == dto.TeamId);
            if (!teamExists)
            {
                throw new Exception($"Team with ID {dto.TeamId} doesn't exists");
            }
            var player = new Player
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                TeamId = dto.TeamId
            };
            _context.Players.Add(player);
            await _context.SaveChangesAsync();

            return player.Id;
        }
    }
}
