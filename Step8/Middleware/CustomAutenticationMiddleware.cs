using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Step8.Middleware
{
    public class CustomAutenticationMiddleware
    {
        private readonly RequestDelegate _next;

        // Constructor receives the next middleware in the pipeline.
        public CustomAutenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        // Executes for every incoming HTTP request.
        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.User;

            string? CompanyName = context.Request.Headers["CompanyName"];

            //string userName = "Madan";
            
            if (CompanyName == "Misard")
            {
                var isAuthenticationBefore = context.User.Identity?.IsAuthenticated;
                //WE need to prepare the Identity
                //Claims = userinfo
                var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Name , "Madan"),
                        new Claim(ClaimTypes.HomePhone , "72041850##"),
                        new Claim(ClaimTypes.Email , "madan@gmail.com"),
                        new Claim(ClaimTypes.Country , "India")
                    };
                var identity = new ClaimsIdentity(claims, "CustomAuthentication");
                
                //context.User = new ClaimsPrincipal(identity);
                
                var principal = new ClaimsPrincipal(identity);

                await context.SignInAsync(principal);

                context.User = principal;

                var isAuthenticationAfter = context.User.Identity?.IsAuthenticated;
            }
            await _next(context);
        }

    }
}
