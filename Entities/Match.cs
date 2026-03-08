namespace SmartLeagueManager.Entities
{
    public class Match
    {
        public Guid Id { get; set; }
        public DateTime MatchDate { get; set;}

        public int HomeScore { get; set; }
        public int AwayScore { get; set; }
        public Guid HomeTeamId { get; set; }
        public virtual Team HomeTeam { get; set; }
        public Guid AwayTeamId { get; set; }
        public virtual Team AwayTeam { get; set; }
    }
}
