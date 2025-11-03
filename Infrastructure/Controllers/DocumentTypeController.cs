using Application.Ports.Input;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTypeController(IDocumentTypeService DocumentTypeService)
        : ControllerBase
    {
        private readonly IDocumentTypeService _DocumentTypeService = DocumentTypeService;

        [HttpGet]
        public async Task<IActionResult> FindAllAsync()
            => Ok(await _DocumentTypeService.FindAllAsync());
    }
}
