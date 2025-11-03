using Application.Ports.Output;
using AutoMapper;
using Domain.Entities;
using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Adapters
{
    public class DocumentTypeRepository(AppDbContext Context, IMapper Mapper)
        : IDocumentTypeRepository
    {
        private readonly AppDbContext _Context = Context;
        private readonly IMapper _Mapper = Mapper;

        public async Task<List<DocumentTypeDTO>> FindAllAsync()
        {
            var Result = await _Context.DocumentTypes.ToListAsync();

            return _Mapper.Map<List<DocumentTypeDTO>>(Result);
        }

        public async Task<bool> ExistsAsync(long DocumentTypeId)
            => await _Context.DocumentTypes.AnyAsync(dt => dt.Id == DocumentTypeId);
    }
}
