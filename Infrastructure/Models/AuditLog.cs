using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Models
{
    [Table("AuditLogs")]
    public class AuditLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [Required]
        [ForeignKey(nameof(Responsable))]
        public long ResponsableId { get; set; }

        [Required]
        public long EntityId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Entity { get; set; } = string.Empty;

        [Required]
        // ColumnTypeName => NVARCHAR(MAX)
        public string Changes { get; set; } = string.Empty;

        // DefaultValue => SYSUTCDATETIME()
        public DateTime? CreatedAt { get; set; }

        public virtual Patient? Responsable { get; set; }
    }
}
