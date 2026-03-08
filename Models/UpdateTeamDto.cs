using System.ComponentModel.DataAnnotations;

namespace SmartLeagueManager.Models
{
    public class UpdateTeamDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string Country { get; set; }

        public string? LogoUrl { get; set; }
    }
}
