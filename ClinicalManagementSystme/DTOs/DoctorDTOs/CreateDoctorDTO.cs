using ClinicalManagementSystme.Entities.Enum;

namespace ClinicalManagementSystme.DTOs.DoctorDTOs
{
    public class CreateDoctorDTO
    {
        public int ClinicId { get; set; } 
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;
        public Titles Title { get; set; } = default!;
        public int YearsOfExperience { get; set; } 
    }
}
