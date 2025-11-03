using Domain.Entities;

namespace Application.Ports.Output
{
    public interface IPatientRepository
    {
        Task<List<PatientTableDTO>> FindAllAsync();

        Task<PatientDTO> FindByDocumentAsync(string Document, long DocumentTypeId);

        Task<List<AuditLogDTO>> GetAuditLogsAsync(long PatientId);

        Task<PatientDTO> GetAsync(long PatientId);

        Task<PatientDTO> CreateAsync(PatientRequestDTO PatientRequestDTO, long ResponsableId);

        Task<PatientDTO> UpdateAsync(long PatientId, PatientRequestDTO PatientRequestDTO, long ResponsableId);

        Task<bool> DeleteAsync(long PatientId, long ResponsableId);

        Task<bool> ExistsByDocumentAsync(string Document, long? PatientId);
    }
}
