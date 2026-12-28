using ClinicalManagementSystme.Contexts;
using ClinicalManagementSystme.Entities;
using ClinicalManagementSystme.Repository.Contract;
using Microsoft.EntityFrameworkCore;

namespace ClinicalManagementSystme.Repository
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        public DoctorRepository(ClinicContext context) : base(context) { }
        
        public async Task<IEnumerable<Doctor>> GetAllWithClinicName(CancellationToken ct = default)
        {
           return await _context.Doctors.Include(doctor => doctor.Clinic)
                                  .AsNoTracking()
                                  .ToListAsync();
        }

        public async Task<Doctor?> GetByIdWithClinicName(int id, CancellationToken ct = default)
        {
            return await _context.Doctors.Include(doctor => doctor.Clinic)
                                         .FirstOrDefaultAsync(doctor => doctor.Id == id);
        }
    }
}
