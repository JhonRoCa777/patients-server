using Domain.Entities;

namespace Application.Ports.Input
{
    public interface IDocumentTypeService
    {
        Task<List<DocumentTypeDTO>> FindAllAsync();
    }
}
