using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Step8.Interfaces;
using System.Security.Claims;

namespace Step8.Middleware
{
    public class CustomAutenticationJWTMiddleware
    {
        private readonly RequestDelegate _next;
        
        public CustomAutenticationJWTMiddleware(RequestDelegate next)
        {
            _next = next;
            
        }

        
        public async Task InvokeAsync(HttpContext context , IAuthenticationJWTService _jwtAuthenticateService)
        {
            var user = context.User;

            string? CompanyName = context.Request.Headers["CompanyName"];

            //ClaimsPrincipal? principal = _cookieAuthenticateService.Authenticate(CompanyName);

            string token = _jwtAuthenticateService.GenerateToken(CompanyName);


            if(token != null)
            {
                context.Response.Headers["Authorization"] = token;
            }

            await _next(context);
        }

    }
}
