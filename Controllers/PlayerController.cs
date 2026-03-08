using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Services;
using SmartLeagueManager.Models;
using SmartLeagueManager.Data;

namespace SmartLeagueManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlayerController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly IPlayerService _playerService;
        public PlayerController(AppDbContext context, IPlayerService playerService)
        {
            _playerService = playerService;
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PlayerDto>>> GetPlayers()
        {
            var players = await _playerService.GetAllAsync();
            return Ok(players);
        }
        [HttpPost]
        public async Task<ActionResult> CreatePlayer(CreatePlayerDto dto)
        {
            try
            {
                var newPlayerId = await _playerService.CreateAsync(dto);
                return Created($"api/players/{newPlayerId}", null);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlayer(Guid id)
        {
            var player = await _context.Players.FindAsync(id);

            if (player == null)
            {
                return NotFound($"Nie znaleziono zawodnika o ID: {id}");
            }

            try
            {
                _context.Players.Remove(player);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception)
            {
                return BadRequest("Nie można usunąć zawodnika, ponieważ ma przypisane gole lub asysty.");
            }
        }
    }
}
