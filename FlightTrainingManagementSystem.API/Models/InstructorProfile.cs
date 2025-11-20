using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightTrainingManagementSystem.API.Models
{
    public class InstructorProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public string Bio { get; set; }

        public string Certifications { get; set; } // Optional CSV or normalized later
    }
}