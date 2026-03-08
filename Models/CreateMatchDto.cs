using System.ComponentModel.DataAnnotations;

namespace SmartLeagueManager.Models
{
    public class CreateMatchDto
    {
        [Required]
        public Guid HomeTeamId { get; set; }
        [Required]
        public Guid AwayTeamId { get; set; }
        [Required]
        public DateTime Date { get; set; }
        public List<CreateGoalDto> Goals { get; set; } = new List<CreateGoalDto>();
    }
}
