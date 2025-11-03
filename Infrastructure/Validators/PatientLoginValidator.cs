using Application.Ports.Output;
using Domain.Entities;
using FluentValidation;
namespace Infrastructure.Validators
{
    public class PatientLoginValidator : AbstractValidator<PatientLoginDTO>
    {
        public PatientLoginValidator(IDocumentTypeRepository DocumentTypeRepository)
        {
            RuleFor(p => p.Document)
                .NotEmpty().WithMessage("Campo Obligatorio")
                .MinimumLength(6).WithMessage("Máximo 6 Caracteres")
                .MaximumLength(10).WithMessage("Máximo 10 Caracteres");

            RuleFor(p => p.DocumentTypeId)
                .NotNull().WithMessage("Campo Obligatorio")
                .GreaterThan(0).WithMessage("Debe ser mayor a 0")
                .MustAsync(async (Id, ct) => await DocumentTypeRepository.ExistsAsync(Id))
                    .WithMessage("Registro NO Existente"); ;
        }
    }
}