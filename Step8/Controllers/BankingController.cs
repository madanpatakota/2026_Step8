using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Step8.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BankingController : ControllerBase
    {
        [HttpGet]
        [Route("GetAccountBalance")]
        public IActionResult GetAccountBalance()
        {
            // cookie is avaible or not ??
            var cookie = HttpContext.Request.Cookies[".AspNetCore.Cookies"];
           
            var isAuthetniction = HttpContext.User.Identity.IsAuthenticated;


            if (isAuthetniction)
            {
                return Ok(new
                {
                    AccountHolder = User.Identity.Name,
                    AccountNumber = "XXXX1234",
                    Balance = 50000
                });
            }
            else
            {
                return Unauthorized("User is not Authenticated");
            }

        }


        [HttpGet]
        [Route("GetTransactionHistory")]
        public IActionResult GetTransactionHistory()
        {
            // Allow only authenticated users.
            if (HttpContext.User.Identity?.IsAuthenticated != true)
            {
                return Unauthorized("User is not authenticated");
            }

            return Ok(new[]
            {
                new { TransactionId = 101, Type = "Credit", Amount = 10000 },
                new { TransactionId = 102, Type = "Debit", Amount = 2000 },
                new { TransactionId = 103, Type = "Credit", Amount = 5000 }
            });
        }



        [HttpGet]
        [Route("GetBankInformation")]
        public IActionResult GetBankInformation()
        {
            // Authentication is not required.
            return Ok(new
            {
                BankName = "ICICI Bank",
                Branch = "Bangalore",
                WorkingHours = "9 AM to 4 PM"
            });
        }


        //how to get the user information claims
        [HttpGet]
        [Route("GetUserClaims")]
        public IActionResult GetUserClaims()
        {
            if (HttpContext.User.Identity?.IsAuthenticated != true)
            {
                return Unauthorized("User is not authenticated");
            }


            //select * from employee
            //selct eid , ephone , email from employee

            var claims = HttpContext.User.Claims.Select(claim => new
            {
                CliamType = claim.Type,
                CliamValue = claim.Value,
            }).ToList();

            return Ok(claims);


        }


    }

}

