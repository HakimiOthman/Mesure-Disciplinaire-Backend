using AutoMapper;
using MesureDisciplinaire.Autorization;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Helpers;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

namespace MesureDisciplinaire.Services
{
    public class AuthService : IAuthService
    {

        private readonly DataDbContext _dataDbContext;
        private readonly IJwtService _jwtService;
        private readonly IEmployeeService _employeeService;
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
        public AuthService(DataDbContext dataDbContext, IJwtService jwtService, IMapper mapper, IEmployeeService employeeService)
        {
            _dataDbContext = dataDbContext;
            _jwtService = jwtService;
            _mapper = mapper;
            _employeeService = employeeService;

        }
        public async Task<AuthResponse> registration(RegisterModel model)
        {

            if (_dataDbContext.Users.FirstOrDefault(x => x.Email == model.Email) is not null)
            {
                return new AuthResponse { Message = "l'email existe déja" };
            }
            if (_dataDbContext.Users.FirstOrDefault(x => x.EmployeeId == model.Id) is not null)
            {
                return new AuthResponse { Message = "l'identifiant existe déja" };
            }

            //var newUser = AutoMapper.registerModelToUser(model);
            var newUser = _mapper.Map<User>(model);
            var newEmployee = new Employee();
            if (newEmployee is null)
            {
                return new AuthResponse { Message = "Erreur lors de la création de l'utilisateur" };
            }
            newEmployee.Id = model.Id;
            newEmployee.Cin = model.Cin;
            newEmployee.First_Name = model.First_Name;
            newEmployee.Last_Name = model.Last_Name;
            newEmployee.Email = model.Email;
            newEmployee.CreationDate = DateTime.Now;
            newEmployee.WithAccount = true; // Set the WithAccount property to true
            var result = await _employeeService.createEmployee(newEmployee);
            if(result != null)
            {
            newUser.EmployeeId = model.Id;
            newUser.CIN = model.Cin;
            newUser.First_Name = model.First_Name;
            newUser.Last_Name = model.Last_Name;
            newUser.Email = model.Email;
            newUser.Role = model.Role ?? "guest"; // Default to "guest" if Role is not provided
            newUser.Account_Status = "Active"; // Default account status
            newUser.CreationDate = DateTime.Now;
            newUser.Employee = newEmployee; // Associate the Employee with the User
            newUser.Password = hashPassword(model.Password);
            }

            Console.WriteLine( " Test " + model.GetType());
            foreach ( var p in model.GetType().GetProperties() )
            {
                Console.WriteLine($"Attribute Name: {p}");
            }
            Console.WriteLine(" Test " + newEmployee.GetType());
            foreach (var p in newEmployee.GetType().GetProperties())
            {
                Console.WriteLine($"Attribute Name: {p}");
            }
            try
            {
                _dataDbContext.Users.Add( newUser );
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
                user = _dataDbContext.Users
                    .Include(r => r.Employee)
                    .FirstOrDefault(x => x.EmployeeId == model.Id);

            else
                user = _dataDbContext.Users
                    .Include(r => r.Employee)
                    .FirstOrDefault(x => x.Email == model.Email);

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
            Console.WriteLine($"Userr Loooogin  ID ==== {user.Employee.Id}");
            Console.WriteLine($"Userr Loooogin BU ==== {user.Employee.Business_Unit}");
            var token = await _jwtService.createJwtToken(user);


            authResponse.Message = "bienvenue ! ";
            authResponse.Token = new JwtSecurityTokenHandler().WriteToken(token);
            authResponse.IsAuthenticated = true;
            authResponse.ExpiresOn = token.ValidTo;
            authResponse.Business_Unit = user.Employee.Business_Unit ?? string.Empty;
            authResponse.Role = user.Role;
            authResponse.Username = user.First_Name + " " + user.Last_Name;
            authResponse.EmployeeId = user.EmployeeId ?? string.Empty; // Ensure EmployeeId is not null
            return authResponse;
        }

    }
}

