using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Models
{
    [Table("Patients")]
    public class Patient
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [ForeignKey(nameof(DocumentType))]
        public long DocumentTypeId { get; set; }

        [Required]
        [MaxLength(10)]
        public string Document { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string LastName { get; set; } = string.Empty;

        public DateOnly BirthDate { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(120)]
        public string? Email { get; set; }

        public virtual DocumentType? DocumentType { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = new byte[8];

        // DefaultValue => TRUE
        public bool? IsActive { get; set; }

        public virtual ICollection<AuditLog>? AuditLogs { get; set; }
    }
}
