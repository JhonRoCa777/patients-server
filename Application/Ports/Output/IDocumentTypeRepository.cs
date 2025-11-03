using Domain.Entities;

namespace Application.Ports.Output
{
    public interface IDocumentTypeRepository
    {
        Task<List<DocumentTypeDTO>> FindAllAsync();

        Task<bool> ExistsAsync(long DocumentTypeId);
    }
}
