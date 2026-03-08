using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Data;
using SmartLeagueManager.Entities;
using SmartLeagueManager.Models;

namespace SmartLeagueManager.Services
{
    public class MatchService : IMatchService
    {
        private readonly AppDbContext _context;
        public MatchService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> CreateMatchAsync(CreateMatchDto dto)
        {
            if (dto.HomeTeamId == dto.AwayTeamId)
            {
                throw new Exception("Team can't play against itself!");
            }
            var match = new Match
            {
                Id = Guid.NewGuid(),
                HomeTeamId = dto.HomeTeamId,
                AwayTeamId = dto.AwayTeamId,
                MatchDate = dto.Date,
                HomeScore = 0,
                AwayScore = 0
            };

            _context.Matches.Add(match);
            var scorerIds = dto.Goals.Select(x => x.ScorerId).Distinct().ToList();

            var players = await _context.Players
                .Where(x => scorerIds.Contains(x.Id))
                .ToListAsync();

            foreach (var goalDto in dto.Goals)
            {
                var scorer = players.FirstOrDefault(p => p.Id == goalDto.ScorerId);
                if (scorer == null)
                {
                    throw new Exception($"Didn't find the player with id: {goalDto.ScorerId}");
                }
                bool isHomePlayer = scorer.TeamId == dto.HomeTeamId;
                bool isAwayPlayer = scorer.TeamId == dto.AwayTeamId;
                if(!isHomePlayer && !isAwayPlayer)
                {
                    throw new Exception($"Player {scorer.FirstName} {scorer.LastName} doesn't play for any of the playing teams");
                }
                if (isHomePlayer)
                {
                    if (goalDto.IsOwnGoal) match.AwayScore++;
                    else match.HomeScore++;
                }
                else
                {
                    if (goalDto.IsOwnGoal) match.HomeScore++;
                    else match.AwayScore++;
                }
                    var goal = new Goal
                    {
                        Id = Guid.NewGuid(),
                        Match = match,
                        MatchId = match.Id,
                        ScorerId = goalDto.ScorerId,
                        AssistantId = goalDto.AssistantId,
                        Minute = goalDto.Minute,
                        IsOwnGoal = goalDto.IsOwnGoal
                    };
                _context.Goals.Add(goal);
            }

            await _context.SaveChangesAsync();

            return match.Id;
        }
    }
}
