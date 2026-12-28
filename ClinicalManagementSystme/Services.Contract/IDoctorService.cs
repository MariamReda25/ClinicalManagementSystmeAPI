using ClinicalManagementSystme.DTOs.DoctorDTOs;

namespace ClinicalManagementSystme.Services.Contract
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync(CancellationToken ct = default);
        Task<DoctorDTO?> GetDoctorByIdAsync(int id, CancellationToken ct);

        Task<DoctorDTO?> CreateDoctorAsync(CreateDoctorDTO doctorDTO, CancellationToken ct);

        Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDTO doctorDTO, CancellationToken ct);
        Task<bool> DeleteDoctorAsync(int id, CancellationToken ct);
    }
}
