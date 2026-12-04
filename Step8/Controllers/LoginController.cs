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

    }
}
