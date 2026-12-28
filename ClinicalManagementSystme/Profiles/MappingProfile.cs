using AutoMapper;
using ClinicalManagementSystme.DTOs.ClinicDTOs;
using ClinicalManagementSystme.DTOs.DoctorDTOs;
using ClinicalManagementSystme.Entities;

namespace ClinicalManagementSystme.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {

            MapClinic();
            MapDoctor();
        }

        private void MapClinic()
        {
            CreateMap<CreateClinicDTO, Clinic>();
            CreateMap<UpdateClinicDTO, Clinic>();
            CreateMap<Clinic, ClinicDTO>();
            CreateMap<ClinicDTO, Clinic>();
        }

        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDTO>();
            CreateMap<CreateDoctorDTO, Doctor>();
            CreateMap<UpdateDoctorDTO, Doctor>();
        }
    }
}
