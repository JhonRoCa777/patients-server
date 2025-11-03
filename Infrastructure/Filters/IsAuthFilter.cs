using Application.Ports.Output;
using Domain.Entities;
using Domain.Exceptions.Types;
using Microsoft.AspNetCore.Mvc.Filters;
using System.IdentityModel.Tokens.Jwt;

namespace Infrastructure.Filters
{
    public class IsAuthFilter : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var _JwtRepository = context.HttpContext.RequestServices.GetRequiredService<IJwtRepository>();
            var _JwtSettingsDTO = context.HttpContext.RequestServices.GetRequiredService<JwtSettingsDTO>();

            var Token = context.HttpContext.Request.Cookies[_JwtSettingsDTO.Name];

            var Principal = _JwtRepository.ValidateToken(Token!);

            var SubClaim = Principal.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)
                ?? throw new PatientNotAuthException();

            context.HttpContext.Items[_JwtSettingsDTO.Name] = SubClaim.Value;
        }
    }
}
