namespace Domain.Entities
{
    public record PatientLoginDTO(
        long DocumentTypeId,
        string Document
    )
    { }

    public record PatientResponsableDTO(
        long Id,
        string Document,
        string FirstName,
        string LastName
    )
    { }

    public record PatientDTO(
        long Id,
        long DocumentTypeId,
        string Document,
        string FirstName,
        string LastName,
        DateOnly BirthDate,
        string? PhoneNumber,
        string? Email,
        byte[]? RowVersion
    )
    { }

    public record PatientTableDTO(
        long Id,
        DocumentTypeDTO DocumentType,
        string Document,
        string FirstName,
        string LastName,
        string? PhoneNumber,
        string? Email
    )
    { }

    public record PatientRequestDTO(
        long DocumentTypeId,
        string Document,
        string FirstName,
        string LastName,
        DateOnly BirthDate,
        string? PhoneNumber,
        string? Email,
        string? RowVersion
    )
    { }

    public record PatientRequestBytesDTO
    {
        public long DocumentTypeId { get; set; }
        public string Document { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public byte[] RowVersion { get; set; } = new byte[8];
    }
}