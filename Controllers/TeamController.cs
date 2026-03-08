using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Data;
using SmartLeagueManager.Entities;
using SmartLeagueManager.Models;
using System.Security.Cryptography.X509Certificates;


namespace SmartLeagueManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TeamController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Team>>> GetTeams()
        {
            return await _context.Teams.ToListAsync();
        }
        [HttpPost]
        public async Task<ActionResult<Team>> CreateTeam(CreateTeamDto dto) // 1. Przyjmujemy DTO
        {
            // 2. Ręcznie tworzymy obiekt bazy danych na podstawie DTO
            var team = new Team
            {
                Id = Guid.NewGuid(),      // Generujemy nowe ID
                Name = dto.Name,          // Przepisujemy nazwę
                Country = dto.Country,    // Przepisujemy kraj
                LogoUrl = dto.LogoUrl     // Przepisujemy URL logo
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            // 3. Zwracamy wynik
            // Uwaga: Upewnij się, że nameof wskazuje na metodę, która pobiera 1 drużynę (zwykle GetTeam, a nie GetTeams)
            return CreatedAtAction(nameof(GetTeams), new { id = team.Id }, team);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTeam(Guid id)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null)
            {
                return NotFound($"Couldn't find the team with id: {id}");
            }
            _context.Teams.Remove(team);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTeam(Guid id, UpdateTeamDto dto)
        {
            var team = await _context.Teams.FindAsync(id);
            if (team == null) return NotFound();

            team.Name = dto.Name;
            team.Country = dto.Country;
            team.LogoUrl = dto.LogoUrl; // <--- Ważne dla edycji!

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
