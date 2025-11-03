using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Models
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<DocumentType> DocumentTypes { get; set; }

        public DbSet<Patient> Patients { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<DocumentType>(entity =>
            {
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasIndex(e => e.Document).IsUnique();

                entity.Property(a => a.IsActive)
                    .HasDefaultValue(true);
            });

            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.Property(a => a.Changes)
                    .HasColumnType("NVARCHAR(MAX)");

                entity.Property(a => a.CreatedAt)
                    .HasDefaultValueSql("SYSUTCDATETIME()");
            });
        }
    }
}
