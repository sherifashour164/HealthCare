using HealthCare.DAL.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.DAL.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Many-to-Many: Patient <-> Doctor through Appointment
            builder.Entity<Patient>()
                .HasMany(p => p.Doctors)
                .WithMany(d => d.Patients)
                .UsingEntity<Appointment>(
                    right => right.HasOne(a => a.Doctor).WithMany(d => d.Appointments).HasForeignKey(a => a.DoctorId),
                    left => left.HasOne(a => a.Patient).WithMany(p => p.Appointments).HasForeignKey(a => a.PatientId));
        }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
    }
}
