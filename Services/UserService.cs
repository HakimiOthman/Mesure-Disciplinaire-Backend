using AutoMapper;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Hubs;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using System.Security.Cryptography;

namespace MesureDisciplinaire.Services
{
    public class UserService : IUserService
    {
        private readonly DataDbContext _dataDbContext;
        private AuthService authService = new AuthService();
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IMapper _mapper;
        private const int saltSize = 16;
        // size of hashed password
        private const int keySize = 32;
        private const int iteration = 10000;
        private static readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA256;
        private const char delimiter = ';';

        public UserService(DataDbContext dataDbContext , IHubContext<NotificationHub> hubContext, IMapper mapper) 
        { 
            _dataDbContext = dataDbContext;
            _hubContext = hubContext; 
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<List<User>> getUsers()
        {
            var users = await _dataDbContext.Users
                //.Where(u => u.Account_Status != "Supprimé" && !u.Deleted)
                .Include(u => u.Employee) // Inclure les infos Employé
                .ToListAsync();

            return users;
        }

        //public async Task<List<User>> getUsers()
        //{
        //    List<User> users = await _dataDbContext.Users.Where(u => u.Account_Status != "Supprimé" && !u.Deleted).ToListAsync();
        //    return users; 
        //}

        public async Task<User?> getUserById(string id) 
        {
            User user = await _dataDbContext.Users
                                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
            {
                return null; 
            }
            user.Password = ""; 
            return user;
        }
        public async Task<User> createUser(User user)
        {
            _dataDbContext.Users.Add(user);
            await _dataDbContext.SaveChangesAsync();
            return user;
        }

        public void updateUser(User user, User updated)
        {
            _dataDbContext.Attach(user); 
            Type type = user.GetType();
            PropertyInfo[] properties = type.GetProperties();
            foreach (PropertyInfo property in properties)
            {
                if (property.Name != "Id" )
                {
                    object updatedValue = property.GetValue(updated);
                    if (updatedValue != null && !(updatedValue is string str && string.IsNullOrEmpty(str)))
                    {
                        property.SetValue(user, updatedValue);
                    }
                }
            }
            _dataDbContext.SaveChanges();
        }

        public async Task<String> UpdateUser(string id, User user)
        {
            try
            {
                if (id != user.Id)
                {
                    throw new ArgumentException("User ID mismatch");
                }
                if( user.Password=="" || user.Password == null)
                {
                    user.Password =  _dataDbContext.Users.FirstOrDefault(u => u.Id == id).Password;
                    _dataDbContext.Entry(_dataDbContext.Users.FirstOrDefault(u => u.Id == id)).State = EntityState.Detached;

                }
                else
                {
                    user.Password = authService.hashPassword(user.Password); 
                }
                
                _dataDbContext.Entry(user).State = EntityState.Modified;
                int affectedRows = await _dataDbContext.SaveChangesAsync();
                if (affectedRows == 0)
                    return "NoContent";
                return "Success"; 
            }catch (Exception ex)
            {
                Console.WriteLine(" ==========> Error : " + ex.Message);
                return ex.Message;
            }
        }

        public async Task<String> UpdateUserAccount(string id, dynamic data)
        {
            //string email = data.GetProperty("email").GetString();
            //string password = data.GetProperty("password").GetString();
            //string accountStatus = data.GetProperty("account_Status").GetString();
            //string role = data.GetProperty("role").GetString();
            //bool send = data.GetProperty("send").GetBoolean();

            Console.WriteLine(" ==========> UpdateUserAccount called with id: " + id);  
            Console.WriteLine(" ==========> Data: " + data);

            try
            { 
                var user = await _dataDbContext.Users.FirstOrDefaultAsync(u => u.Id == id);
                Console.WriteLine(" ==========> Account Status: " + data["account_Status"]);
                //if (data["password"] == "" )
                //    user.Password = authService.hashPassword(user.Password);
                //Console.WriteLine(this.hashPassword(data["password"].ToString()));
                //Console.WriteLine(this.hashPassword(data["password"].ToString()));

                user.Password = this.hashPassword(data["password"].ToString());
                Console.WriteLine(" ==========> Password hashed: " + user.Password);    
                user.Email = data["email"];
                user.Account_Status = data["account_Status"];
                user.Role = data["role"];
                Console.WriteLine(" ==========> User found: " + user.ToString());
                _dataDbContext.Users.Update(user);
                int affectedRows = await _dataDbContext.SaveChangesAsync();
                if (affectedRows == 0)
                    return "NoContent";
                return "Success";
            }
            catch (Exception ex)
            {
                Console.WriteLine(" ==========> Error : " + ex.Message);
                return ex.Message;
            }
        }
        public string hashPassword(string password)
        {
            // create salt
            var salt = RandomNumberGenerator.GetBytes(saltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iteration, _hashAlgorithm, keySize);
            return string.Join(delimiter, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }
        public async Task<string> DeleteEmployeeAccount(string id)
        {
            var user = await _dataDbContext.Users.FindAsync(id);
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }
            user.Deleted = true;
            _dataDbContext.Users.Update(user);
            // Maybe we'll need supervisor info
            ////update the supervisor value in users included
            //foreach (var item in _dataDbContext.Users.Where(u => u.SupervisorId == id))
            //{
            //    item.Supervisor = null;
            //    item.SupervisorId = null; 
            //}
            await _dataDbContext.SaveChangesAsync();
            return "Success";
        }

        public async Task DeleteUser(string id)
        {
            var user = await _dataDbContext.Users.FindAsync(id);
            Console.Write(user);
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }
            user.Deleted = true;
            _dataDbContext.Users.Update(user);
            // Maybe w'll need supervisor info
            ////update the supervisor value in users included
            //foreach (var item in _dataDbContext.Users.Where(u => u.SupervisorId == id))
            //{
            //    item.Supervisor = null;
            //    item.SupervisorId = null; 
            //}
            await _dataDbContext.SaveChangesAsync();

        }

        public async Task RemoveUser(string id)
        {
            var user = await _dataDbContext.Users.FindAsync(id);
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }
            user.Account_Status = "Supprimé";
            user.Deleted = true;
            _dataDbContext.Users.Update(user);
            //var employee = await _dataDbContext.Employees.FirstOrDefaultAsync(e => e.Id == user.EmployeeId);
            //if (employee == null)
            //{
            //    throw new ArgumentException("Employee not found");
            //}
            //employee.WithAccount = false;// Remove the user from the employee
            //_dataDbContext.Employees.Update(employee);

            // Maybe w'll need supervisor info
            ////update the supervisor value in users included
            //foreach (var item in _dataDbContext.Users.Where(u => u.SupervisorId == id))
            //{
            //    item.Supervisor = null;
            //    item.SupervisorId = null; 
            //}
            await _dataDbContext.SaveChangesAsync();

        }

        public async Task<string> VerifyAccount(string id)
        {
            try
            {
                var user = await _dataDbContext.Users.FindAsync(id);
                if (user != null)
                {
                    user.Account_Status = "Active";
                    await _dataDbContext.SaveChangesAsync();
                    //await _hubContext.Clients.All.SendAsync("fromHub","Notification for a special user  !! ");
                    //NotificationHub notificationHub = new NotificationHub();
                    //notificationHub.sendTestNotif("ljlz");
                    return user.Email;

                }
                else
                {
                    throw new Exception("User not found"); // Example custom exception
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to verify account", ex); // Rethrow exception for centralized error handling
            }
        }

        public async Task<List<Notification>> getNotifications(string user)
        {
            List<Notification> result = await _dataDbContext.Notifications.Where(x =>  x.UserId == user ).ToListAsync();
            if(result.Count == 0)
            {
                return null; 
            }
            return result; 
        }
        
        public async Task<string> addAccount( string id, Account account )
        {
            User user = await _dataDbContext.Users.FindAsync(id);
            if ( user  != null )
            {
                if (user.Account_Status != "Supprimé")
                    return "has account";
                try
                {
                    user.Email = account.Email;
                    user.Account_Status = account.Account_Status;
                    user.Role = account.Role;
                    user.Password = authService.hashPassword(account.Password);
                    _dataDbContext.SaveChanges();
                    return "Done";
                }
                catch( Exception ex)
                {
                    return "email exists";
                }
                
            }
            return null; 
        }

        
    }
}
