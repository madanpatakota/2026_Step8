using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Step8.Interfaces;
using System.Security.Claims;

namespace Step8.Middleware
{
    public class CustomAutenticationMiddleware
    {
        private readonly RequestDelegate _next;
        //private readonly IAuthenticationCookieService _cookieAuthenticateService;

        // Constructor receives the next middleware in the pipeline.
        public CustomAutenticationMiddleware(RequestDelegate next)
        {
            _next = next;
            //_cookieAuthenticateService = cookieAuthenticateService;
        }

        // Executes for every incoming HTTP request.
        public async Task InvokeAsync(HttpContext context , IAuthenticationCookieService _cookieAuthenticateService)
        {
            var user = context.User;

            string? CompanyName = context.Request.Headers["CompanyName"];

            ClaimsPrincipal? principal = _cookieAuthenticateService.Authenticate(CompanyName);

            await context.SignInAsync(principal);   //create cookie

            //await context.SignOutAsync(principal);  //delete cookie


            context.User = principal;

            var isAuthenticationAfter = context.User.Identity?.IsAuthenticated;

            await _next(context);
        }

    }
}
