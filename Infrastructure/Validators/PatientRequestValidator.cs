using Application.Ports.Output;
using Domain.Entities;
using FluentValidation;
namespace Infrastructure.Validators
{
    public class PatientRequestValidator : AbstractValidator<PatientRequestDTO>
    {
        public PatientRequestValidator(IDocumentTypeRepository DocumentTypeRepository)
        {
            RuleFor(p => p.Document)
                .NotEmpty().WithMessage("Campo Obligatorio")
                .MinimumLength(6).WithMessage("Máximo 6 Caracteres")
                .MaximumLength(10).WithMessage("Máximo 10 Caracteres");

            RuleFor(p => p.FirstName)
                .NotEmpty().WithMessage("Campo Obligatorio")
                .MaximumLength(80).WithMessage("Máximo 80 Caracteres");

            RuleFor(p => p.LastName)
                .NotEmpty().WithMessage("Campo Obligatorio")
                .MaximumLength(80).WithMessage("Máximo 80 Caracteres");

            RuleFor(p => p.BirthDate)
                .Must(bd => bd != default)
                .WithMessage("Campo Obligatorio")
                .Must(date => date <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("No Fecha Futura");

            RuleFor(p => p.PhoneNumber)
                .MaximumLength(20).When(p => !string.IsNullOrWhiteSpace(p.PhoneNumber))
                .WithMessage("Máximo 20 Caracteres");

            RuleFor(p => p.Email)
                .MaximumLength(120).When(p => !string.IsNullOrWhiteSpace(p.Email))
                .WithMessage("Máximo 120 Caracteres")
                .EmailAddress().When(p => !string.IsNullOrWhiteSpace(p.Email))
                .WithMessage("Formato NO Válido");

            RuleFor(p => p.DocumentTypeId)
                .NotNull().WithMessage("Campo Obligatorio")
                .GreaterThan(0).WithMessage("Debe ser mayor a 0")
                .MustAsync(async (Id, ct) => await DocumentTypeRepository.ExistsAsync(Id))
                    .WithMessage("Registro NO Existente"); ;
        }
    }
}