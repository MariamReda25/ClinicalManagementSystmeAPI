using ClinicalManagementSystme.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicalManagementSystme.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(doctor => doctor.FullName)
                    .IsRequired()
                    .HasMaxLength(100);


            builder.HasIndex(doctor => doctor.Email).IsUnique();
            builder.Property(doctor => doctor.Email)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.HasIndex(doctor => doctor.Phone).IsUnique();
            builder.Property(doctor => doctor.Phone)
                    .IsRequired()
                    .HasMaxLength(20);


            builder.Property(doctor => doctor.Title)
                   .HasConversion<string>()
                   .HasMaxLength(20);

            builder.HasOne(doctor => doctor.Clinic)
                    .WithMany(clinic => clinic.Doctors)
                    .HasForeignKey(doctor => doctor.ClinicId)
                    .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
