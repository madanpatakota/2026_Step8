using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.IdentityModel.Tokens;
using Step8.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Step8.Services
{
    public class AuthenticationJWTService : IAuthenticationJWTService
    {
        public string? GenerateToken(string? CompanyName)
        {
            //how we prepare the JSonwebtoken(JWT)
            if (CompanyName != "Misard")
            {
                return null;
            }

            List<Claim> newclaims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Name , "Madan"),
                        new Claim(ClaimTypes.HomePhone , "72041850##"),
                        new Claim(ClaimTypes.Email , "madan@gmail.com"),
                        new Claim(ClaimTypes.Country , "India"),
                        new Claim(ClaimTypes.Role ,   "SuperAdmin")
                    };

            //your password
            //var Key = "AQW1234567";  //128 bits atelates yiour key should be

            var Key = "MISARD-Banking-Demo-Secret-Key-2026";
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));

            //algoritham
            var creds       = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //token
            //claims , signaturekey
            var JWTTokenObject = new JwtSecurityToken(
                claims: newclaims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
                );

            string str = new JwtSecurityTokenHandler().WriteToken(JWTTokenObject);

            return str;

        }
    }
}



//Bank 


//Token


//Issuer 
//Audiance
//secreatkey
//algoritham


//AI simpley connect ai 


// when ever i was 3+ no AI