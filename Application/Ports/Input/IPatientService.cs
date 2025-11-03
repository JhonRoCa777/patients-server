using Domain.Entities;

namespace Application.Ports.Input
{
    public interface IPatientService
    {
        Task<List<PatientTableDTO>> FindAllAsync();

        Task<List<AuditLogDTO>> GetAuditLogsAsync(long PatientId);

        Task<PatientDTO> GetAsync(long PatientId);

        Task<PatientDTO> CreateAsync(PatientRequestDTO PatientRequestDTO, long ResponsableId);

        Task<PatientDTO> UpdateAsync(long PatientId, PatientRequestDTO PatientRequestDTO, long ResponsableId);

        Task<bool> DeleteAsync(long PatientId, long ResponsableId);
    }
}
