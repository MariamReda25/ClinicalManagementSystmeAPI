using AutoMapper;
using ClinicalManagementSystme.DTOs.DoctorDTOs;
using ClinicalManagementSystme.Entities;
using ClinicalManagementSystme.Repository.Contract;
using ClinicalManagementSystme.Services.Contract;

namespace ClinicalManagementSystme.Services
{
    public class DoctorService:IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository,IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }

  
        public async Task<IEnumerable<DoctorDTO>> GetAllDoctorsAsync(CancellationToken ct = default)
        {
          var doctors =  await _doctorRepository.GetAllWithClinicName(ct);
          return _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
        }

        public async Task<DoctorDTO?> GetDoctorByIdAsync(int id, CancellationToken ct)
        {
          var doctor =  await _doctorRepository.GetByIdWithClinicName(id, ct);
            if (doctor is not null)
                return _mapper.Map<DoctorDTO>(doctor);

            return null;
        }

        public async Task<DoctorDTO?> CreateDoctorAsync(CreateDoctorDTO doctorDTO, CancellationToken ct)
        {
           var doctor = _mapper.Map<Doctor>(doctorDTO);
           var isCreated = await _doctorRepository.AddAsync(doctor, ct)>0;

            return isCreated?_mapper.Map<DoctorDTO>(doctor):null;
        }

        public async Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDTO doctorDTO, CancellationToken ct)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;
            _mapper.Map(doctorDTO, doctor);
            doctor.UpdatedAt = DateTime.Now;

            return await _doctorRepository.UpdateAsync()>0;
        }

        public async Task<bool> DeleteDoctorAsync(int id, CancellationToken ct)
        {
            var doctor = await _doctorRepository.GetByIdAsync(id, ct);
            if (doctor is null)
                return false;
            return await _doctorRepository.DeleteAsync(doctor, ct) > 0;
        }
    }
}
