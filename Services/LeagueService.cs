using Microsoft.EntityFrameworkCore;
using SmartLeagueManager.Data;
using SmartLeagueManager.Models;

namespace SmartLeagueManager.Services
{
    public class LeagueService : ILeagueService
    {
        private readonly AppDbContext _context;

        public LeagueService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<StandingsDto>> GetStandingsAsync()
        {
            var teams = await _context.Teams.ToListAsync();
            var matches = await _context.Matches.ToListAsync();

            var standings = new List<StandingsDto>();

            foreach (var team in teams)
            {
                var stats = new StandingsDto
                {
                    TeamName = team.Name
                };

                var teamMatches = matches.Where(m => m.HomeTeamId == team.Id || m.AwayTeamId == team.Id);

                foreach (var match in teamMatches)
                {
                    stats.MatchesPlayed++;

                    bool isHome = match.HomeTeamId == team.Id;
                    int myScore = isHome ? match.HomeScore : match.AwayScore;
                    int opponentScore = isHome ? match.AwayScore : match.HomeScore;

                    stats.GoalsScored += myScore;
                    stats.GoalsLost += opponentScore;

                    if (myScore > opponentScore)
                    {
                        stats.Points += 3;
                    }
                    else if (myScore == opponentScore)
                    {
                        stats.Points += 1;
                    }
                }

                standings.Add(stats);
            }

            return standings
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.GoalDifference)
                .ThenBy(s => s.TeamName);
        }
    }
}
