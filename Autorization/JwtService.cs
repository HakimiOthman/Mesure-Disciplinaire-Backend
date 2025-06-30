using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Helpers;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MesureDisciplinaire.Autorization
{
    public class JwtService : IJwtService
    {

        private readonly JwtToken _jwt;
        public JwtService( IOptions<JwtToken> jwt) {
            _jwt = jwt.Value; 
        }

        public async Task<JwtSecurityToken> createJwtToken(User user)
        {
            if (user.photo == null)
            {
                user.photo = "";
            }
            Console.WriteLine($"Employeeee Business Unit  ==== {user.Employee.Business_Unit}");
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.First_Name + " " + user.Last_Name),
        new Claim("photo", user.photo),
        new Claim(ClaimTypes.Role, user.Role),
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim("employee_id", user.EmployeeId ?? ""),// Custom claim for employee ID
        new Claim("Business_Unit", user.Employee.Business_Unit ?? ""),
       
        };

            var symmerticSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var signingCredentials = new SigningCredentials(symmerticSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken
            (
                expires: DateTime.Now.AddDays(_jwt.DurationInDay),
                signingCredentials: signingCredentials,
                issuer: _jwt.Issuer,
                claims: claims,
                audience: _jwt.Audience
            );

            return jwtSecurityToken;
        }


    }
}
