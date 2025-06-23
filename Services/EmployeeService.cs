using AutoMapper;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.Security.Cryptography;
using Newtonsoft.Json;
using Humanizer;
using MesureDisciplinaire.DTOs;

namespace MesureDisciplinaire.Services
{
    public class EmployeeService : IEmployeeService
    {

        private readonly IMapper _mapper;
        private readonly DataDbContext _dataDbContext;
        private const int saltSize = 16;
        // size of hashed password
        private const int keySize = 32;
        private const int iteration = 10000;
        private static readonly HashAlgorithmName _hashAlgorithm = HashAlgorithmName.SHA256;
        private const char delimiter = ';';
        private readonly IUserService _userService;
        private readonly IEmployeeService _employeeService;

        public EmployeeService(IMapper mapper, DataDbContext dataDbContext, IUserService userService)
        {
            _mapper = mapper;
            _dataDbContext = dataDbContext;
            _userService = userService;

        }
        public async Task<List<Entities.Employee>> GetEmployees()
        {
            List<Entities.Employee> employees = await _dataDbContext.Employees.Where(u => u.Deleted != true).ToListAsync();
            if (employees.Count == 0)
            {
                return null;
            }
            return employees.Select(u => _mapper.Map<Entities.Employee>(u)).ToList();
        }

        public async Task<Employee?> getEmployeeById(string id)
        {
            // Assuming _context is your DbContext
            return await _dataDbContext.Employees
                                 .Include(e => e.Supervisor)  // Include supervisor
                                 .FirstOrDefaultAsync(e => e.Id == id && e.Deleted == false);
        }
        public async Task<User?> getEmployeeAccountById(string id)
        {
            // Assuming _context is your DbContext
            return await _dataDbContext.Users
                             .Include(u => u.Employee)  // Include employee
                             .FirstOrDefaultAsync(u => u.EmployeeId == id && u.Deleted == false);
        }

        public async Task<IEnumerable<Employee>> GetEmployeesWithoutAccountsAsync()
        {
            return await _dataDbContext.Employees
                .Where(e => e.WithAccount == false || e.WithAccount == null)
                .ToListAsync();
        }
        public async Task<Employee> createEmployee(Employee employee)
        {
            _dataDbContext.Employees.Add(employee);
            await _dataDbContext.SaveChangesAsync();
            return employee;
        }
        public async Task<Employee> createEmployeeAccount(Employee employee, User user)
        {
            Console.WriteLine("befor transtaction");
            using var transaction = await _dataDbContext.Database.BeginTransactionAsync();
            Console.WriteLine("after transtaction");
            try
            {
                _dataDbContext.Employees.Add(employee);
                await _dataDbContext.SaveChangesAsync();


                // Validate user data
                if (string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(user.Password))
                {
                    await transaction.RollbackAsync();
                }


                var createdUser = await _userService.createUser(user);
                if (createdUser == null)
                {
                    await transaction.RollbackAsync();
                }


                transaction.Commit();
                return employee;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }

        }

        public async Task<Employee> updateFullEmployee(AddEmployeeWithAccountDto dto)
        {
            Console.WriteLine("befor transtaction");
            using var transaction = await _dataDbContext.Database.BeginTransactionAsync();
            Console.WriteLine("after transtaction");
            try
            {
                //                using var transaction = await _dataDbContext.Database.BeginTransactionAsync();
                //                Console.WriteLine("after transtaction");
                // your code
                Console.WriteLine($"Employee ID: {dto.employeeData.Id}");
                _dataDbContext.Employees.Update(dto.employeeData);


                //var existingEmployee = await _employeeService.getEmployeeById(dto.employeeData.Id);
                //Console.WriteLine(existingEmployee != null ? "Employee found" : "Employee not found");  
                //Console.WriteLine(existingEmployee.Id);
                //Console.WriteLine(existingEmployee.ToString());
                //existingEmployee.Cin = dto.employeeData.Cin ?? string.Empty;
                //existingEmployee.Id = dto.employeeData.Id ?? string.Empty;
                //existingEmployee.Cin = dto.employeeData.Cin ?? string.Empty;
                //existingEmployee.Gender = dto.employeeData.Gender ?? string.Empty;
                //existingEmployee.Last_Name = dto.employeeData.Last_Name ?? string.Empty;
                //existingEmployee.First_Name = dto.employeeData.First_Name ?? string.Empty;
                //existingEmployee.Birth_Date = dto.employeeData.Birth_Date ?? DateTime.Now;
                //existingEmployee.Address = dto.employeeData.Address ?? string.Empty;
                //existingEmployee.Tel = dto.employeeData.Tel ?? string.Empty;
                //existingEmployee.Position = dto.employeeData.Position ?? string.Empty;
                //existingEmployee.Site = dto.employeeData.Site ?? string.Empty;
                //existingEmployee.Department = dto.employeeData.Department ?? string.Empty;
                //existingEmployee.Business_Unit = dto.employeeData.Business_Unit ?? string.Empty;
                //existingEmployee.Segment = dto.employeeData.Segment ?? string.Empty;
                //existingEmployee.Local_Job_Title = dto.employeeData.Local_Job_Title ?? string.Empty;
                //existingEmployee.Hiring_Date = dto.employeeData.Hiring_Date ?? DateTime.Now;
                //existingEmployee.Email = dto.employeeData.WithAccount && dto.userData != null ?
                //                       dto.userData.Email : dto.employeeData.Email ?? string.Empty;
                //existingEmployee.Status = dto.employeeData.Status ?? string.Empty;
                //existingEmployee.SupervisorId = dto.employeeData.SupervisorId ?? string.Empty;
                //existingEmployee.WithAccount = dto.employeeData.WithAccount;
                //existingEmployee.Deleted = dto.employeeData.Deleted ?? false;
                //existingEmployee = _mapper.Map<Entities.Employee>(dto.employeeData);
                //var existingUser = await _dataDbContext.Users
                //    .FirstOrDefaultAsync(u => u.EmployeeId == dto.employeeData.Id);
                //_dataDbContext.Employees.Update(existingEmployee);  
                //existingUser.CIN = dto.userData.CIN ?? string.Empty;
                //existingUser.Last_Name = dto.userData.Last_Name ?? string.Empty;
                //existingUser.First_Name = dto.userData.First_Name ?? string.Empty;
                //existingUser.Email = dto.userData.Email ?? string.Empty;
                //existingUser.Password = hashPassword(dto.userData.Password) ?? string.Empty;
                //existingUser.EmployeeId = dto.userData.EmployeeId;
                ////Employee = dto.userData.Employee,
                //existingUser.SupervisorId = dto.userData.SupervisorId;
                ////Supervisor = dto.userData.Supervisor,
                //existingUser.Account_Status = dto.userData.Account_Status ?? string.Empty;
                //existingUser.Role = dto.userData.Role ?? string.Empty;
                //existingUser.Deleted = false;
                //existingUser.CreationDate = DateTime.Now;
                //existingEmployee = _mapper.Map<Entities.Employee>(dto.userData);
                var user = await _dataDbContext.Users
                    .FirstOrDefaultAsync(u => u.EmployeeId == dto.employeeData.Id);
                Console.WriteLine($"User found: {user != null}");
                Console.WriteLine($"User ID: {user?.Id}");
                if (user == null && dto.userData != null)
                {
                    dto.userData.EmployeeId = dto.employeeData.Id;
                    dto.userData.Deleted = false;
                    dto.userData.Account_Status = "Active";
                    dto.userData.CreationDate = DateTime.Now;

                    await _dataDbContext.Users.AddAsync(dto.userData);
                }
                else if (user != null && dto.userData != null)
                {
                    user.CIN = dto.userData.CIN ?? string.Empty;
                    user.Last_Name = dto.userData.Last_Name ?? string.Empty;
                    user.First_Name = dto.userData.First_Name ?? string.Empty;
                    user.Email = dto.userData.Email ?? string.Empty;
                    user.Password = hashPassword(dto.userData.Password) ?? string.Empty;
                    user.SupervisorId = dto.userData.SupervisorId;
                    user.Account_Status = "Active";
                    user.Role = dto.userData.Role ?? string.Empty;
                    user.Deleted = false;
                    user.CreationDate = DateTime.Now;
                    Console.WriteLine(user.ToString());
                    _dataDbContext.Users.Update(user);
                }
                int affectedRows = await _dataDbContext.SaveChangesAsync();

                if (affectedRows == 0)
                {
                    await transaction.RollbackAsync();
                    throw new Exception("No changes were made to the database.");
                }

                await transaction.CommitAsync();
                Console.WriteLine("After transaction commit");

                return dto.employeeData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                await transaction.RollbackAsync();
                throw;
            }


        }
        public async Task<bool> AddMultipleEmployeesAsync(List<Entities.Employee> employees)
        {
            try
            {
                foreach (var emp in employees)
                {
                    _dataDbContext.Employees.Add(emp);
                }
                await _dataDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        //public async Task<string> addEmployeeAccount(User user)
        //{
        //    try
        //    {
        //        Console.WriteLine("ana f serviceeeee");
        //        // Check if user already exists based on some unique field like email or username
        //        var existingUser = await _dataDbContext.Users
        //            .FirstOrDefaultAsync(u => u.Email == user.Email); // or use Username

        //        if (existingUser != null)
        //        {
        //            return "User already exists";
        //        }

        //        // Optional: Initialize values such as Deleted = false
        //        user.Deleted = false;
        //        user.Password = hashPassword(user.Password);

        //        await _dataDbContext.Users.AddAsync(user);
        //        await _dataDbContext.SaveChangesAsync();

        //        return "added";
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception (omitted for brevity)
        //        return $"error: {ex.Message}";
        //    }
        //}
        public string hashPassword(string password)
        {
            // create salt
            var salt = RandomNumberGenerator.GetBytes(saltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iteration, _hashAlgorithm, keySize);
            return string.Join(delimiter, Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }
        public async Task DeleteEmployee(string id)
        {
            // Find the employee
            var employee = await _dataDbContext.Employees.FindAsync(id);

            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            // Set SupervisorId = null for all subordinates
            var subordinates = _dataDbContext.Employees.Where(e => e.SupervisorId == id);
            await foreach (var subordinate in subordinates.AsAsyncEnumerable())
            {
                subordinate.SupervisorId = null;
                _dataDbContext.Employees.Update(subordinate); // optional, EF may track this automatically
            }

            // Soft delete the employee
            employee.Deleted = true;
            _dataDbContext.Employees.Update(employee);

            // Soft delete the user account if exists
            var user = await _dataDbContext.Users.FirstOrDefaultAsync(u => u.EmployeeId == id);
            if (user != null)
            {
                Console.WriteLine("User found for deletion: " + user.Id);
                user.Account_Status = "Supprimé";
                user.Deleted = true;
                _dataDbContext.Users.Update(user);
            }

            await _dataDbContext.SaveChangesAsync();
        }



        public async Task RemoveEmployee(string id)
        {
            var employee = await _dataDbContext.Employees.FindAsync(id);

            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            // Nullify SupervisorId for subordinates
            var subordinates = _dataDbContext.Employees.Where(e => e.SupervisorId == id);
            await foreach (var subordinate in subordinates.AsAsyncEnumerable())
            {
                subordinate.SupervisorId = null;
            }

            // Soft delete employee
            employee.Deleted = true;
            _dataDbContext.Employees.Update(employee);

            // Delete user account
            var user = await _dataDbContext.Users
                .FirstOrDefaultAsync(u => u.EmployeeId == id);

            if (user != null)
            {
                _dataDbContext.Users.Remove(user); // Or soft-delete
            }

            await _dataDbContext.SaveChangesAsync();
        }

        public async Task<string> UpdateEmployee(string id, Employee employee)
        {
            try
            {
                if (id != employee.Id)
                    return "User ID mismatch";

                var existingEmployee = await _dataDbContext.Employees.FindAsync(id);
                if (existingEmployee == null)
                    return "Employee not found";

                // Mise à jour des champs
                existingEmployee.Cin = employee.Cin;
                existingEmployee.Gender = employee.Gender;
                existingEmployee.Last_Name = employee.Last_Name;
                existingEmployee.First_Name = employee.First_Name;
                existingEmployee.Address = employee.Address;
                existingEmployee.Tel = employee.Tel;
                existingEmployee.Position = employee.Position;
                existingEmployee.Site = employee.Site;
                existingEmployee.Department = employee.Department;
                existingEmployee.Business_Unit = employee.Business_Unit;
                existingEmployee.Segment = employee.Segment;
                existingEmployee.Local_Job_Title = employee.Local_Job_Title;
                existingEmployee.Hiring_Date = employee.Hiring_Date;
                existingEmployee.Email = employee.Email;
                //existingEmployee.Supervisor = employee.Supervisor;
                existingEmployee.SupervisorId = employee.SupervisorId;
                existingEmployee.Status = employee.Status;
                existingEmployee.Birth_Date = employee.Birth_Date;
                existingEmployee.Deleted = employee.Deleted;
                existingEmployee.WithAccount = employee.WithAccount;
                var user = await _dataDbContext.Users
                    .FirstOrDefaultAsync(u => u.EmployeeId == id);
                if (user != null)
                {
                    existingEmployee.WithAccount = true;
                    user.Account_Status = "Inactive";
                    _dataDbContext.Users.Update(user);
                    await _dataDbContext.SaveChangesAsync();
                }
                int affectedRows = await _dataDbContext.SaveChangesAsync();
                return affectedRows > 0 ? "Success" : "No changes made";
            }
            catch (Exception ex)
            {
                Console.WriteLine(" ==========> Error : " + ex.Message);
                return "Error: " + ex.Message;
            }
        }






        public async Task<List<Entities.Employee>> getEmployeesByBU(string bu)
        {
            List<Entities.Employee> employees = await _dataDbContext.Employees
                                       .Where(u => (u.Business_Unit == bu || u.Business_Unit == null))
                                       .ToListAsync();
            if (employees.Count == 0)
            {
                return null;
            }
            return employees.Select(u => _mapper.Map<Entities.Employee>(u)).ToList(); ;
        }

        public async Task<UserAr> AddUserArs(UserAr userAr)
        {
            try
            {
                _dataDbContext.UserArs.Add(userAr);
                await _dataDbContext.SaveChangesAsync();
                return userAr;
            }
            catch (Exception ex)
            {
                return null;
            }


        }
        public async Task<UserAr> GetUserArs(string userId)
        {
            return await _dataDbContext.UserArs.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<object> GetDocumentParams(int sanctionId)
        {

            var res = await _dataDbContext.SanctionRequests
                .Where(sr => sr.Id == sanctionId)
                .Select(sr => new
                {
                    sr.Fault.Title,
                    sr.Fault.TitleAr,
                    sr.Request_Date,
                    sr.Employee.Id,
                    sr.Employee.Cin,
                }).FirstOrDefaultAsync();
            Console.WriteLine("Service -------- : "+ res);
            Console.WriteLine(res.Cin + res.Id + res.Title); 


            return res;
        }

        public async Task<EmployeeDetailsStatistics> GetEmployeeWithStatistics(string userId)
        {
            Console.WriteLine("Service : Getting employee statistics for userId: " + userId);
            EmployeeDetailsStatistics eds = _mapper.Map<EmployeeDetailsStatistics>(await _dataDbContext.Employees.FirstOrDefaultAsync(u => u.Id == userId));
            int faultsNum = await _dataDbContext.SanctionRequests.CountAsync(sr => sr.EmployeeId == userId && sr.validate == true); // all sanctions that have been validated by the HR herself and belong to this employee
            int requestsNum = await _dataDbContext.SanctionRequests.CountAsync(sr => sr.EmployeeId == userId); // all sanctions that belong to this employee
            eds.faultsNumber = faultsNum;
            eds.requestsNumber = requestsNum;
            Console.WriteLine(eds.ToString());
            return eds;
        }
    }
}
