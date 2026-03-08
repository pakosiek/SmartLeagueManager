namespace SmartLeagueManager.Models
{
    public class StandingsDto
    {
        public string TeamName { get; set; }
        public int  MatchesPlayed { get; set; }
        public int Points { get; set; }
        public int GoalsScored { get; set; }
        public int GoalsLost { get; set; }
        public int GoalDifference => GoalsScored - GoalsLost;
    }
}
