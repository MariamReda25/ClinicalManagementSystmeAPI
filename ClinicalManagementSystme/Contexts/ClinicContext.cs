using ClinicalManagementSystme.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicalManagementSystme.Contexts
{
    public class ClinicContext:DbContext
    {
        public ClinicContext(DbContextOptions<ClinicContext> options):base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Clinic> Clinics { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
    }
}
