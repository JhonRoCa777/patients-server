using Application.Ports.Input;
using Domain.Entities;
using Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [IsAuthFilter]
    public class PatientController(IPatientService PatientService, JwtSettingsDTO JwtSettingsDTO)
        : ControllerBase
    {
        private readonly IPatientService _PatientService = PatientService;
        private readonly JwtSettingsDTO _JwtSettingsDTO = JwtSettingsDTO;

        [HttpGet]
        public async Task<IActionResult> Index()
            => Ok(await _PatientService.FindAllAsync());

        [HttpGet("{PatientId}")]
        public async Task<IActionResult> Get(long PatientId)
            => Ok(await _PatientService.GetAsync(PatientId));

        [HttpGet("{PatientId}/history")]
        public async Task<IActionResult> GetAuditLogsAsync(long PatientId)
            => Ok(await _PatientService.GetAuditLogsAsync(PatientId));

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PatientRequestDTO PatientRequestDTO)
            => Ok(await _PatientService.CreateAsync(
                    PatientRequestDTO,
                    long.TryParse(HttpContext.Items[_JwtSettingsDTO.Name]?.ToString(), out var userId) ? userId : -1
             ));

        [HttpPut("{PatientId}")]
        public async Task<IActionResult> Put(long PatientId, [FromBody] PatientRequestDTO PatientRequestDTO)
            => Ok(await _PatientService.UpdateAsync(
                    PatientId,
                    PatientRequestDTO,
                    long.TryParse(HttpContext.Items[_JwtSettingsDTO.Name]?.ToString(), out var userId) ? userId : -1
             ));

        [HttpDelete("{PatientId}")]
        public async Task<IActionResult> Delete(long PatientId)
            => Ok(await _PatientService.DeleteAsync(
                    PatientId,
                    long.TryParse(HttpContext.Items[_JwtSettingsDTO.Name]?.ToString(), out var userId) ? userId : -1
             ));
    }
}
