using Microsoft.EntityFrameworkCore;

namespace CareReportManager.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        public DbSet<Patient> Patients { get; set; }
        public DbSet<CareReport> CareReports { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Configure Patient entity
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Gender).HasMaxLength(10);
                entity.Property(e => e.Address).HasMaxLength(200);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.EmergencyContact).HasMaxLength(100);
                entity.Property(e => e.EmergencyContactPhone).HasMaxLength(20);
                entity.Property(e => e.MedicalNotes).HasMaxLength(1000);
            });
            
            // Configure CareReport entity
            modelBuilder.Entity<CareReport>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.CaregiverName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.MorningCare).HasMaxLength(500);
                entity.Property(e => e.AfternoonCare).HasMaxLength(500);
                entity.Property(e => e.EveningCare).HasMaxLength(500);
                entity.Property(e => e.MedicationsGiven).HasMaxLength(500);
                entity.Property(e => e.MealsProvided).HasMaxLength(300);
                entity.Property(e => e.PhysicalCondition).HasMaxLength(300);
                entity.Property(e => e.MentalState).HasMaxLength(300);
                entity.Property(e => e.SpecialNotes).HasMaxLength(1000);
                entity.Property(e => e.Incidents).HasMaxLength(1000);
                entity.Property(e => e.VitalSigns).HasMaxLength(200);
                
                // Configure relationship
                entity.HasOne(d => d.Patient)
                    .WithMany(p => p.CareReports)
                    .HasForeignKey(d => d.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
