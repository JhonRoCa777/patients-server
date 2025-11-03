using System.Security.Claims;

namespace Application.Ports.Output
{
    public interface IJwtRepository
    {
        string GenerateToken(string UserId);

        ClaimsPrincipal ValidateToken(string Token);
    }
}
