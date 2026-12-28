using ClinicalManagementSystme.Entities;

namespace ClinicalManagementSystme.Repository.Contract
{
    public interface IDoctorRepository:IGenericRepository<Doctor>
    {

        public Task<IEnumerable<Doctor>> GetAllWithClinicName(CancellationToken ct = default);
        public Task<Doctor?> GetByIdWithClinicName(int id,CancellationToken ct = default);
    }
}
