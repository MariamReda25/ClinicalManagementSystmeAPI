using ClinicalManagementSystme.Entities.Enum;

namespace ClinicalManagementSystme.Entities
{
    public class Doctor:BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;
        public int YearsOfExperience { get; set; }

        public Titles Title { get; set; }

        #region Doctor-Clinic Relation
        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = default!;
        #endregion
    }
}
