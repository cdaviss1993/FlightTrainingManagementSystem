using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightTrainingManagementSystem.API.Models
{
    public class ExamRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PilotId { get; set; }

        [ForeignKey("PilotId")]
        [InverseProperty("ExamRecordsAsPilot")]
        public User Pilot { get; set; }

        [Required]
        public int InstructorId { get; set; }

        [ForeignKey("InstructorId")]
        [InverseProperty("ExamRecordsAsInstructor")]
        public User Instructor { get; set; }

        [Required]
        public string ExamType { get; set; } // e.g., Solo, Cross-Country, Checkride

        public bool Passed { get; set; }

        public DateTime SignedOffAt { get; set; }

        public string Comments { get; set; }
    }
}