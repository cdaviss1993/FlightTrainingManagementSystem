using Microsoft.EntityFrameworkCore;
using FlightTrainingManagementSystem.API.Models;

namespace FlightTrainingManagementSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<PilotProfile> PilotProfiles { get; set; }
        public DbSet<InstructorProfile> InstructorProfiles { get; set; }
        public DbSet<FlightLog> FlightLogs { get; set; }
        public DbSet<ExamRecord> ExamRecords { get; set; }
        public DbSet<Aircraft> Aircraft { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User → PilotProfile (1:1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.PilotProfile)
                .WithOne(p => p.User)
                .HasForeignKey<PilotProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User → InstructorProfile (1:1)
            modelBuilder.Entity<User>()
                .HasOne(u => u.InstructorProfile)
                .WithOne(i => i.User)
                .HasForeignKey<InstructorProfile>(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User → FlightLogs (as Pilot)
            modelBuilder.Entity<User>()
                .HasMany(u => u.FlightLogs)
                .WithOne(f => f.Pilot)
                .HasForeignKey(f => f.PilotId)
                .OnDelete(DeleteBehavior.Restrict);

            // User → FlightLogs (as Instructor)
            modelBuilder.Entity<User>()
                .HasMany(u => u.SignedLogs)
                .WithOne(f => f.Instructor)
                .HasForeignKey(f => f.SignedOffBy)
                .OnDelete(DeleteBehavior.SetNull);

            // User → ExamRecords (as Pilot)
            modelBuilder.Entity<User>()
                .HasMany(u => u.ExamRecordsAsPilot)
                .WithOne(e => e.Pilot)
                .HasForeignKey(e => e.PilotId)
                .OnDelete(DeleteBehavior.Cascade);

            // User → ExamRecords (as Instructor)
            modelBuilder.Entity<User>()
                .HasMany(u => u.ExamRecordsAsInstructor)
                .WithOne(e => e.Instructor)
                .HasForeignKey(e => e.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Aircraft → FlightLogs
            modelBuilder.Entity<Aircraft>()
                .HasMany(a => a.FlightLogs)
                .WithOne(f => f.Aircraft)
                .HasForeignKey(f => f.AircraftId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}