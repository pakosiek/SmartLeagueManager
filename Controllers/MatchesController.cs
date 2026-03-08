using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Models;
using SmartLeagueManager.Services;
namespace SmartLeagueManager.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatchesController : ControllerBase
    {
        private readonly IMatchService _matchService;
        public MatchesController(IMatchService matchService)
        {
            _matchService = matchService;
        }
        [HttpPost]
        public async Task<ActionResult> CreateMatch(CreateMatchDto dto)
        {
            try
            {
                var id = await _matchService.CreateMatchAsync(dto);
                return Ok($"Match creater with id: {id}");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
