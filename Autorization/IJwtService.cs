using MesureDisciplinaire.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace MesureDisciplinaire.Autorization
{
    public interface IJwtService 
    {
        public Task<JwtSecurityToken> createJwtToken(User user); 
    }
}
