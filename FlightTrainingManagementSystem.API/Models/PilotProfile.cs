using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightTrainingManagementSystem.API.Models
{
    public class PilotProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public int? InstructorId { get; set; }

        [ForeignKey("InstructorId")]
        public User Instructor { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal TotalHours { get; set; }

        public string LicenseType { get; set; } // e.g., PPL, CPL, ATP
    }
}