using System.ComponentModel.DataAnnotations;

namespace SmartLeagueManager.Models
{
    public class CreatePlayerDto
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }
        [Required]
        public Guid TeamId { get; set; }
    }
}
