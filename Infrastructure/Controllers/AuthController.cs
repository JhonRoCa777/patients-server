using Application.Ports.Output;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        IJwtRepository JwtRepository, JwtSettingsDTO JwtSettingsDTO, IPatientRepository PatientRepository
    ) : ControllerBase
    {
        private readonly IJwtRepository _JwtRepository = JwtRepository;
        private readonly JwtSettingsDTO _JwtSettingsDTO = JwtSettingsDTO;
        private readonly IPatientRepository _PatientRepository = PatientRepository;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] PatientLoginDTO PatientLoginDTO)
        {
            var PatientDTO = await _PatientRepository.FindByDocumentAsync(PatientLoginDTO.Document, PatientLoginDTO.DocumentTypeId);

            var token = _JwtRepository.GenerateToken(PatientDTO.Id.ToString());

            Response.Cookies.Append(_JwtSettingsDTO.Name, token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddMinutes(_JwtSettingsDTO.ExpireMinutes)
            });

            return Ok();
        }

        [HttpGet("verify")]
        public IActionResult Verify()
        {
            var token = Request.Cookies[_JwtSettingsDTO.Name];
            _JwtRepository.ValidateToken(token!);
            return Ok(new { valid = true });
        }

        [HttpGet("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete(_JwtSettingsDTO.Name);
            return Ok();
        }
    }
}