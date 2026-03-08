using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Models;
using SmartLeagueManager.Services;
using SmartLeagueManager.Data;

namespace SmartLeagueManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeagueController : ControllerBase
    {
        private readonly AppDbContext _context;

        private readonly ILeagueService _leagueService;

        public LeagueController(AppDbContext context, ILeagueService leagueService)
        {
            _leagueService = leagueService;
            _context = context;
        }

        [HttpGet("standings")]
        public async Task<ActionResult<IEnumerable<StandingsDto>>> GetTable()
        {
            var table = await _leagueService.GetStandingsAsync();
            return Ok(table);
        }
        [HttpGet("top-scorers")]
        public async Task<ActionResult<List<TopScorerDto>>> GetTopScorers()
        {
            var topScorers = await _context.Goals
                .Where(g => !g.IsOwnGoal)
                .GroupBy(g => g.Scorer)
                .Select(group => new TopScorerDto
                {
                    PlayerName = group.Key.FirstName + " " + group.Key.LastName,
                    TeamName = group.Key.Team.Name,
                    Goals = group.Count()
                })
                .OrderByDescending(x => x.Goals)
                .Take(5)
                .ToListAsync();

            return Ok(topScorers);
        }
    }
}