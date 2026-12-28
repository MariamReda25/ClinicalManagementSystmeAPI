using ClinicalManagementSystme.DTOs.ClinicDTOs;

namespace ClinicalManagementSystme.Services.Contract
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDTO>> GetAllClinicsAsync(CancellationToken ct=default);

        Task<ClinicDTO?> GetClinicByIdAsync(int id, CancellationToken ct = default);

        Task<ClinicDTO?> CreateClinicAsync(CreateClinicDTO clinicDTO, CancellationToken ct = default);

        Task<bool> UpdateClinciAsync(int id,UpdateClinicDTO clinicDTO, CancellationToken ct = default);
        Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default);
        Task<bool> SetStatusAsync(int id, UpdateClinicStatusDTO clinicStatusDTO,CancellationToken ct=default);


    }
}
