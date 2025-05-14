using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Models;

namespace MesureDisciplinaire.Interfaces
{
    public interface IAuthService
    {

        Task<AuthResponse> login(LoginModel model);
        Task<AuthResponse> registration( RegisterModel model);
        
        // for hashing password before saving it
        string hashPassword(string password);
        bool verifyPassword(string passwordHash, string inputPasswor);
    }
}
