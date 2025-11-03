namespace Domain.Entities
{
    public record AuditLogDTO(
        long Id,
        PatientResponsableDTO Responsable,
        long EntityId,
        string Entity,
        string Changes,
        DateTime CreatedAt
    )
    { }
}