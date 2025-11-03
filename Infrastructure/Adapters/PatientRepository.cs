using Application.Ports.Output;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions.Types;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Adapters
{
    public class PatientRepository(AppDbContext Context, IMapper Mapper)
        : IPatientRepository
    {
        private readonly AppDbContext _Context = Context;
        private readonly IMapper _Mapper = Mapper;

        public async Task<List<PatientTableDTO>> FindAllAsync()
        {
            var PatientList = await _Context.Patients
                                        .Include(p => p.DocumentType)
                                        .Where(p => p.IsActive == true)
                                        .OrderByDescending(p => p.Id)
                                        .ToListAsync();

            return _Mapper.Map<List<PatientTableDTO>>(PatientList);
        }

        public async Task<PatientDTO> FindByDocumentAsync(string Document, long DocumentTypeId)
        {
            var Patient = await _Context.Patients
                .Where(p => p.Document == Document)
                .Where(p => p.DocumentTypeId == DocumentTypeId)
                .FirstOrDefaultAsync() ?? throw new PatientNotFoundException();

            if (Patient.IsActive.HasValue && !Patient.IsActive.Value)
                throw new PatientNotActiveException();

            return _Mapper.Map<PatientDTO>(Patient);
        }

        public async Task<PatientDTO> GetAsync(long PatientId)
        {
            var Patient = await this.FindAsync(PatientId);
            return _Mapper.Map<PatientDTO>(Patient);
        }

        public async Task<List<AuditLogDTO>> GetAuditLogsAsync(long PatientId)
        {
            var Patient = await this.FindAsync(PatientId);

            var Name = _Context.Model.FindEntityType(typeof(Patient))?.GetTableName()!;

            var AuditLogs =  await _Context.AuditLogs
                .Include(a => a.Responsable)
                .Where(a => a.Entity == Name)
                .Where(a => a.EntityId == PatientId)
                .ToListAsync();

            return _Mapper.Map<List<AuditLogDTO>>(AuditLogs);
        }

        public async Task<PatientDTO> CreateAsync(PatientRequestDTO PatientRequestDTO, long ResponsableId)
        {
            if (await this.ExistsByDocumentAsync(PatientRequestDTO.Document))
                throw new PatientExistsException();

            using var transaction = await _Context.Database.BeginTransactionAsync();

            var Patient = _Mapper.Map<Patient>(PatientRequestDTO);

            await _Context.Patients.AddAsync(Patient);
            await _Context.SaveChangesAsync();

            await _Context.AuditLogs.AddAsync(new AuditLog
            {
                ResponsableId = ResponsableId,
                EntityId = Patient.Id,
                Entity = _Context.Model.FindEntityType(typeof(Patient))?.GetTableName()!,
                Changes = JsonSerializer.Serialize(Patient)
            });

            await _Context.SaveChangesAsync();

            await transaction.CommitAsync();

            return _Mapper.Map<PatientDTO>(Patient);
        }

        public async Task<PatientDTO> UpdateAsync(long PatientId, PatientRequestDTO PatientRequestDTO, long ResponsableId)
        {
            if (await this.ExistsByDocumentAsync(PatientRequestDTO.Document, PatientId))
                throw new PatientExistsException();

            using var transaction = await _Context.Database.BeginTransactionAsync();

            var Patient = await this.FindAsync(PatientId);

            var PatientFromDto = _Mapper.Map<PatientRequestBytesDTO>(PatientRequestDTO);

            if (!PatientFromDto.RowVersion.SequenceEqual(Patient.RowVersion))
                throw new PatientConcurrentException(JsonSerializer.Serialize(Patient));

            _Context.Entry(Patient).CurrentValues.SetValues(PatientFromDto);
            await _Context.SaveChangesAsync();

            await _Context.AuditLogs.AddAsync(new AuditLog
            {
                ResponsableId = ResponsableId,
                EntityId = Patient.Id,
                Entity = _Context.Model.FindEntityType(typeof(Patient))?.GetTableName()!,
                Changes = JsonSerializer.Serialize(Patient)
            });

            await _Context.SaveChangesAsync();

            await transaction.CommitAsync();

            return _Mapper.Map<PatientDTO>(Patient);
        }

        public async Task<bool> DeleteAsync(long PatientId, long ResponsableId)
        {
            using var transaction = await _Context.Database.BeginTransactionAsync();

            var Patient = await this.FindAsync(PatientId);

            Patient.IsActive = false;

            await _Context.SaveChangesAsync();

            await _Context.AuditLogs.AddAsync(new AuditLog
            {
                ResponsableId = ResponsableId,
                EntityId = Patient.Id,
                Entity = _Context.Model.FindEntityType(typeof(Patient))?.GetTableName()!,
                Changes = JsonSerializer.Serialize(Patient)
            });

            await _Context.SaveChangesAsync();

            await transaction.CommitAsync();

            return true;
        }

        public async Task<bool> ExistsByDocumentAsync(string Document, long? PatientId = null)
            => await _Context.Patients
                .AnyAsync(p => p.Document == Document && (!PatientId.HasValue || p.Id != PatientId.Value));

        /************************************** CUSTOM **************************************/

        private async Task<Patient> FindAsync(long PatientId)
        {
            var Patient = await _Context.Patients
                .Where(p => p.Id == PatientId)
                .FirstOrDefaultAsync() ?? throw new PatientNotFoundException();

            if (Patient.IsActive.HasValue && !Patient.IsActive.Value)
                throw new PatientNotActiveException();

            return Patient;
        }

        //public async Task<bool> DeleteAsync(PatientDTO PatientDTO)
        //{
        //    var Patient = _Mapper.Map<Patient>(PatientDTO);
        //    _Context.Patients.Remove(Patient);
        //    await _Context.SaveChangesAsync();
        //    return true;
        //}
    }
}
