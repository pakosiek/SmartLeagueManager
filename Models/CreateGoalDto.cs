using System.ComponentModel.DataAnnotations;

namespace SmartLeagueManager.Models
{
    public class CreateGoalDto
    {
        [Required]
        public Guid ScorerId { get; set; }
        public Guid? AssistantId { get; set; }
        [Range(1, 120)]
        public int Minute { get; set; }
        public bool IsOwnGoal { get; set; } = false;
    }
}
