using AutoMapper;
using MesureDisciplinaire.Autorization;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

namespace MesureDisciplinaire.Services
{
    public class AuthService : IAuthService
    {

        private readonly DataDbContext _dataDbContext;
        private readonly IJwtService _jwtService;
        private readonly IMapper _mapper;
        // combined value with password in hashing 
        private const int saltSize = 16;
        // size of hashed password
        private const int keySize = 32;
        private const int iteration = 10000;
        private static readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA256;
        private const char delimiter = ';';

        public AuthService()
        {

        }
        public AuthService(DataDbContext dataDbContext, IJwtService jwtService, IMapper mapper)
        {
            _dataDbContext = dataDbContext;
            _jwtService = jwtService;
            _mapper = mapper;
        }
        public async Task<AuthResponse> registration(RegisterModel model)
        {

            if (_dataDbContext.Users.FirstOrDefault(x => x.Email == model.Email) is not null)
            {
                return new AuthResponse { Message = "l'email existe déja" };
            }
            if (_dataDbContext.Users.FirstOrDefault(x => x.Id == model.Id) is not null)
            {
                return new AuthResponse { Message = "l'identifiant existe déja" };
            }

            //var newUser = AutoMapper.registerModelToUser(model);
            var newUser = _mapper.Map<User>(model);
            newUser.Account_Status = "Inactive";
            Console.WriteLine( " Test " + model.GetType());
            foreach ( var p in model.GetType().GetProperties() )
            {
                Console.WriteLine($"Attribute Name: {p}");
            }
            Console.WriteLine(" Test " + newUser.GetType());
            foreach (var p in newUser.GetType().GetProperties())
            {
                Console.WriteLine($"Attribute Name: {p}");
            }
            newUser.Password = hashPassword(newUser.Password);

            try
            {
                _dataDbContext.Add(newUser);
                _dataDbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                return new AuthResponse { Message = ex.Message };
            }
            var token = await _jwtService.createJwtToken(newUser);
            return new AuthResponse
            {

                Message = "votre compte a été créer ! ",
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                IsAuthenticated = true,
                ExpiresOn = token.ValidTo,
                Role = "user",
                Username = newUser.First_Name + " " + newUser.Last_Name   
            };
        }


        // Impliment hashing Password

        public string hashPassword(string password)
        {
            // create salt
            var salt = RandomNumberGenerator.GetBytes(saltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iteration, _hashAlgorithm, keySize);
            return string.Join(delimiter, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        // compare hashed password with input password as the same password can generate diffrent hashes
        public bool verifyPassword(string passwordHash, string inputPassword)
        {
            var parts = passwordHash.Split(delimiter);
            var salt = Convert.FromBase64String(parts[0]);
            var hash = Convert.FromBase64String(parts[1]);
            var inputHashed = Rfc2898DeriveBytes.Pbkdf2(inputPassword, salt, iteration, _hashAlgorithm, keySize);

            return CryptographicOperations.FixedTimeEquals(hash, inputHashed);
        }

        public async Task<AuthResponse> login(LoginModel model)
        {
            var authResponse = new AuthResponse();
            var user = new User(); 
            if (!string.IsNullOrEmpty(model.Id))
                user = _dataDbContext.Users.FirstOrDefault(x => x.Id == model.Id); 
            else
                user = _dataDbContext.Users.FirstOrDefault(x => x.Email == model.Email);

            if (user is null || !verifyPassword(user.Password.ToString(), model.Password.ToString()))
            {
                authResponse.Message = "identifiant ou mot de passe incorrecte"; 
                return authResponse;
            }
            if( user.Account_Status != "Active")
            {
                authResponse.Message = "Votre compte n'est pas encore verifiée";
                return authResponse; 
            }
            var token = await _jwtService.createJwtToken(user);


            authResponse.Message = "bienvenue ! ";
            authResponse.Token = new JwtSecurityTokenHandler().WriteToken(token);
            authResponse.IsAuthenticated = true;
            authResponse.ExpiresOn = token.ValidTo;
            authResponse.Role = "user";
            authResponse.Username = user.First_Name + " " + user.Last_Name;
            return authResponse;
        }

    }
}

