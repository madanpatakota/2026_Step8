using Microsoft.AspNetCore.Mvc;

namespace Step8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {

        [HttpPost]
        [Route("SignIn")]
        public IActionResult SignIn([FromHeader] string userName)
        {
            // Validate the username.
            if (userName != "Madan")
            {
                return Unauthorized("Invalid username");
            }
            string cookie = HttpContext.Request.Cookies[".AspNetCore.Cookies"];

            //"
            // Update the current HTTP request header.
            //Its very very very very very important......
            //HttpContext.Request.Headers["CompanyName"] = "Misard";
            return Ok(cookie);

            //return Ok("Please Pass the 'CompanyName = Misard' as a Request header while connecting to the apis");

        }



        [HttpPost]
        [Route("SignInJWT")]
        public IActionResult SignInJWT([FromHeader] string userName)
        {

            // Check whether the user is already authenticated.
            if (User.Identity?.IsAuthenticated == true)
            {
                return Ok("User is already authenticated");
            }

            string token = Response.Headers["Authorization"].FirstOrDefault();

            // Check whether token generation was successful.
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized("Invalid username");
            }

            return Ok(new { AccessToken = token });

        }

    }
}
