using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightTrainingManagementSystem.API.Models
{
    public class Aircraft
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string TailNumber { get; set; } // e.g., N123AB

        [Required]
        public string Manufacturer { get; set; } // e.g., Cessna, Piper

        [Required]
        public string Model { get; set; } // e.g., 172S, PA-28

        public int Year { get; set; }

        public string Type { get; set; } // e.g., Single-Engine, Multi-Engine, Jet

        [Column(TypeName = "decimal(7,2)")]
        public decimal TachTime { get; set; } // Engine tachometer time

        [Column(TypeName = "decimal(7,2)")]
        public decimal HobbsTime { get; set; } // Time meter (electrical)

        public bool IsActive { get; set; } = true;

        public string Notes { get; set; }

        public ICollection<FlightLog> FlightLogs { get; set; }
    }
}