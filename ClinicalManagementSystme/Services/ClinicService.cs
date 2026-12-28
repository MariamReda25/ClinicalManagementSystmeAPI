using AutoMapper;
using ClinicalManagementSystme.DTOs.ClinicDTOs;
using ClinicalManagementSystme.Entities;
using ClinicalManagementSystme.Repository.Contract;
using ClinicalManagementSystme.Services.Contract;

namespace ClinicalManagementSystme.Services
{
    public class ClinicService:IClinicService
    {
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;

        public ClinicService(IGenericRepository<Clinic> clinicRepository,IMapper mapper)
        {
            _clinicRepository = clinicRepository;
            _mapper = mapper;
        }

        public async Task<ClinicDTO?> CreateClinicAsync(CreateClinicDTO clinicDTO, CancellationToken ct = default)
        {
           var clinic = _mapper.Map<Clinic>(clinicDTO);
           var isCreated = await _clinicRepository.AddAsync(clinic, ct)>0;
            
            if (isCreated)
                return _mapper.Map<ClinicDTO>(clinic);

            return null;
        }

        public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            if (clinic is null)
                return false;

           return await _clinicRepository.DeleteAsync(clinic, ct)>0;
        }

        public async Task<IEnumerable<ClinicDTO>> GetAllClinicsAsync(CancellationToken ct = default)
        {
           var clinics =  await _clinicRepository.GetAllAsync(ct);
           return _mapper.Map<IEnumerable<ClinicDTO>>(clinics);
        }

        public async Task<ClinicDTO?> GetClinicByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id, ct);

            return _mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<bool> SetStatusAsync(int id, UpdateClinicStatusDTO clinicStatusDTO, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id,ct);
            if (clinic is null)
                return false;

            clinic.IsActive = clinicStatusDTO.IsActive;
            clinic.UpdatedAt = DateTime.Now;

            return await _clinicRepository.UpdateAsync() > 0;
        }

        public async Task<bool> UpdateClinciAsync(int id,UpdateClinicDTO clinicDTO, CancellationToken ct = default)
        {
            var clinic = await _clinicRepository.GetByIdAsync(id,ct);
            if (clinic is null)
                return false;
            _mapper.Map(clinicDTO, clinic);
            clinic.UpdatedAt = DateTime.Now;

            return await _clinicRepository.UpdateAsync() > 0;
        }
    }
}
