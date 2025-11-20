using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightTrainingManagementSystem.API.Models
{
    public class FlightLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PilotId { get; set; }

        [ForeignKey("PilotId")]
        public User Pilot { get; set; }

        public DateTime Date { get; set; }

        [Required]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Duration { get; set; }

        [Required]
        public string AircraftType { get; set; }

        public int? AircraftId { get; set; }

        [ForeignKey("AircraftId")]
        public Aircraft Aircraft { get; set; }

        public string FlightType { get; set; }

        public bool DayFlight { get; set; }
        public bool NightFlight { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal PICTime { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal SICTime { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal SimulatedInstrumentTime { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal ActualInstrumentTime { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal CrossCountryTime { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal DualReceivedTime { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal GroundTrainingTime { get; set; }

        // New Tach/Hobbs tracking
        [Column(TypeName = "decimal(7,2)")]
        public decimal? TachStart { get; set; }

        [Column(TypeName = "decimal(7,2)")]
        public decimal? TachEnd { get; set; }

        [Column(TypeName = "decimal(7,2)")]
        public decimal? HobbsStart { get; set; }

        [Column(TypeName = "decimal(7,2)")]
        public decimal? HobbsEnd { get; set; }

        public string Notes { get; set; }

        public int? SignedOffBy { get; set; }

        [ForeignKey("SignedOffBy")]
        public User Instructor { get; set; }

        public DateTime? SignedOffAt { get; set; }
    }
}