using Application.Ports.Input;
using Application.Ports.Output;
using Domain.Entities;

namespace Application.Services
{
    public class PatientService(IPatientRepository PatientRepo)
        : IPatientService
    {
        private readonly IPatientRepository _PatientRepo = PatientRepo;

        public async Task<List<PatientTableDTO>> FindAllAsync()
            => await _PatientRepo.FindAllAsync();

        public async Task<List<AuditLogDTO>> GetAuditLogsAsync(long PatientId)
            => await _PatientRepo.GetAuditLogsAsync(PatientId);

        public async Task<PatientDTO> GetAsync(long PatientId)
            => await _PatientRepo.GetAsync(PatientId);

        public async Task<PatientDTO> CreateAsync(PatientRequestDTO PatientRequestDTO, long ResponsableId)
            => await _PatientRepo.CreateAsync(PatientRequestDTO, ResponsableId);

        public async Task<PatientDTO> UpdateAsync(long PatientId, PatientRequestDTO PatientRequestDTO, long ResponsableId)
            => await _PatientRepo.UpdateAsync(PatientId, PatientRequestDTO, ResponsableId);

        public async Task<bool> DeleteAsync(long PatientId, long ResponsableId)
            => await _PatientRepo.DeleteAsync(PatientId, ResponsableId);
    }
}
