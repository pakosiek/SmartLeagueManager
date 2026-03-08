namespace SmartLeagueManager.Entities
{
    public class Goal
    {
        public Guid Id { get; set; }
        public int Minute { get; set; }
        public bool IsOwnGoal { get; set; }
        public Guid ScorerId { get; set; }
        public virtual Player Scorer { get; set; }
        public Guid? AssistantId { get; set; }
        public virtual Player? Assistant { get; set; }
        public Guid MatchId { get; set; } 
        public virtual Match Match { get; set; }
    }
}
