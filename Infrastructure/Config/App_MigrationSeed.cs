using Bogus;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Infrastructure.Config
{
    public static class App_MigrationSeed
    {
        public static WebApplication UseMigrationSeed (this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                // MIGRATIONS
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();

                // SEEDERS
                // DOCUMENT_TYPES
                if (!db.DocumentTypes.Any())
                {
                    db.DocumentTypes.AddRange(
                        new DocumentType { Name = "C.C" },
                        new DocumentType { Name = "C.E" },
                        new DocumentType { Name = "PASSPORT" }
                    );
                    db.SaveChanges();
                }
                // PATIENTS
                if (!db.Patients.Any())
                {
                    var documentTypes = db.DocumentTypes.ToList();
                    var existingDocs = new HashSet<string>();
                    var patientsToAdd = new List<Patient>();

                    foreach (var dt in documentTypes)
                    {
                        var patientFaker = new Faker<Patient>("es")
                        .RuleFor(p => p.DocumentTypeId, _ => (int)dt.Id)
                        .RuleFor(p => p.Document, f =>
                        {
                            string doc;
                            do
                            {
                                doc = $"{f.Random.Number(11111111, 99999999)}";
                            } while (!existingDocs.Add(doc));
                            return doc;
                        })
                        .RuleFor(p => p.FirstName, f => f.Name.FirstName())
                        .RuleFor(p => p.LastName, f => f.Name.LastName())
                        .RuleFor(p => p.BirthDate,
                            f => DateOnly.FromDateTime(f.Date.Between(DateTime.UtcNow.AddYears(-80), DateTime.UtcNow.AddYears(-20))))
                        .RuleFor(p => p.PhoneNumber, f =>
                            f.Random.Bool(0.85f) // 85% con email, 15% nulos
                                ? f.Phone.PhoneNumber("3#########") : null)
                        .RuleFor(p => p.Email, (f, p) =>
                            f.Random.Bool(0.75f) // 75% con email, 25% nulos
                                ? f.Internet.Email(p.FirstName.ToLower(), p.LastName.ToLower(), "example.com") : null);

                        patientsToAdd.AddRange(patientFaker.Generate(10));
                    }

                    db.Patients.AddRange(patientsToAdd);
                    db.SaveChanges();
                }
                //AUDIT_LOGS
                if (!db.AuditLogs.Any())
                {
                    var patients = db.Patients.AsNoTracking().ToList();
                    var responsable = patients.First();
                    var logs = new List<AuditLog>();
                    var random = new Random();

                    foreach (var p in patients.Skip(1))
                    {
                        DateTime startDate = DateTime.UtcNow.AddDays(-random.Next(1, 30));

                        for (int i = 0; i < 3; i++)
                        {
                            var changes = new Dictionary<string, object?>();

                            p.IsActive = !p.IsActive.GetValueOrDefault(true);
                            changes["IsActive"] = p.IsActive;

                            if (random.NextDouble() < 0.3) p.FirstName = new Faker("es").Name.FirstName();
                            if (random.NextDouble() < 0.3) p.LastName = new Faker("es").Name.LastName();
                            if (random.NextDouble() < 0.2) p.Email = new Faker("es").Internet.Email(p.FirstName, p.LastName);
                            if (random.NextDouble() < 0.2) p.PhoneNumber = new Faker("es").Phone.PhoneNumber("3#########");

                            var jsonChanges = JsonSerializer.Serialize(p);

                            logs.Add(new AuditLog
                            {
                                ResponsableId = responsable.Id,
                                EntityId = p.Id,
                                Entity = "Patients",
                                Changes = jsonChanges,
                                CreatedAt = startDate.AddMinutes(i * 10)
                            });
                        }
                    }

                    db.AuditLogs.AddRange(logs);
                    db.SaveChanges();
                }
            }

            return app;
        }
    }
}
