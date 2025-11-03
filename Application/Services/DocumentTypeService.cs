using Application.Ports.Input;
using Application.Ports.Output;
using Domain.Entities;

namespace Application.Services
{
    public class DocumentTypeService(IDocumentTypeRepository DocumentTypeRepo)
        : IDocumentTypeService
    {
        private readonly IDocumentTypeRepository _DocumentTypeRepo = DocumentTypeRepo;

        public async Task<List<DocumentTypeDTO>> FindAllAsync()
        {
            return await _DocumentTypeRepo.FindAllAsync();
        }
    }
}
