using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FlightTrainingManagementSystem.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string Role { get; set; } // "Pilot", "Instructor", "Admin"

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public PilotProfile PilotProfile { get; set; }
        public InstructorProfile InstructorProfile { get; set; }

        public ICollection<FlightLog> FlightLogs { get; set; } // As Pilot
        public ICollection<FlightLog> SignedLogs { get; set; } // As Instructor
        public ICollection<ExamRecord> ExamRecordsAsPilot { get; set; }
        public ICollection<ExamRecord> ExamRecordsAsInstructor { get; set; }
    }
}