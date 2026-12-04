using System.Security.Claims;

namespace Step8.Interfaces
{
    public interface IAuthenticationCookieService
    {
        ClaimsPrincipal? Authenticate(string? CompanyName);
    }
}
