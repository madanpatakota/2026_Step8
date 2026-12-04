using System.Security.Claims;

namespace Step8.Interfaces
{
    public interface IAuthenticationJWTService
    {
        //token will be HSA
        string? GenerateToken(string? CompanyName);
    }
}
