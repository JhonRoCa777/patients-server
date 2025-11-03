using AutoMapper;
using Domain.Entities;
using Infrastructure.Models;

namespace Infrastructure.Config
{
    public class Profile_Mapper : Profile
    {
        public Profile_Mapper()
        {
            // DOCUMENT_TYPE
            CreateMap<DocumentTypeDTO, DocumentType>().ReverseMap();

            // AUDIT_LOG
            CreateMap<AuditLog, AuditLogDTO>();

            // PATIENT
            CreateMap<Patient, PatientResponsableDTO>();
            CreateMap<Patient, PatientTableDTO>();
            CreateMap<Patient, PatientDTO>().ReverseMap();
            CreateMap<PatientRequestDTO, Patient>();
            CreateMap<PatientRequestDTO, PatientRequestBytesDTO>()
                .ForMember(dest => dest.RowVersion, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.RowVersion)
                        ? new byte[8]
                        : Convert.FromBase64String(src.RowVersion)
                ));
        }
    }
}
