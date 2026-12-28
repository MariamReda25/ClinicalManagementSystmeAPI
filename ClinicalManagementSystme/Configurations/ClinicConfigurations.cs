using ClinicalManagementSystme.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicalManagementSystme.Configurations
{
    public class ClinicConfigurations : IEntityTypeConfiguration<Clinic>
    {
        public void Configure(EntityTypeBuilder<Clinic> builder)
        {
            builder.HasIndex(clinic => clinic.Name).IsUnique();
            builder.Property(clinic => clinic.Name)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(clinic => clinic.Speciality)
                    .IsRequired()
                    .HasMaxLength(100);

            builder.Property(clinic => clinic.Location)
                    .IsRequired()
                    .HasMaxLength(200);

            builder.Property(clinic => clinic.Phone)
                    .IsRequired()
                    .HasMaxLength(20);

        }
    }
}
