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
            var employee = await _dataDbContext.Employees.FindAsync(id);

            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            // Set SupervisorId = null for all employees supervised by this employee
            var subordinates = _dataDbContext.Employees.Where(u => u.SupervisorId == id);
            await foreach (var item in subordinates.AsAsyncEnumerable())
            {
                item.SupervisorId = null;
            }
            //await _userService.DeleteEmployeeAccount(id);

            _dataDbContext.Employees.Remove(employee);
            await _dataDbContext.SaveChangesAsync();
        }

        public async Task RemoveEmployee(string id)
        {
            var employee = await _dataDbContext.Employees.FindAsync(id);
            if (employee == null)
            {
                throw new ArgumentException("User not found");
            }
            employee.Deleted = true;
            _dataDbContext.Employees.Update(employee);
            // Maybe w'll need supervisor info
            ////update the supervisor value in users included
            foreach (var item in _dataDbContext.Employees.Where(u => u.SupervisorId == id))
            {
                item.SupervisorId = null;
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
                existingEmployee.Deleted = false;

                int affectedRows = await _dataDbContext.SaveChangesAsync();
                return affectedRows > 0 ? "Success" : "No changes made";
            }
            catch (Exception ex)
            {
                Console.WriteLine(" ==========> Error : " + ex.Message);
                return "Error: " + ex.Message;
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
            }catch( Exception ex)
            {
                return null; 
            }
           

        }
        public async Task<UserAr> GetUserArs( string userId)
        {
            return await _dataDbContext.UserArs.FirstOrDefaultAsync( u => u.Id == userId);
        }

        public async Task<object> GetDocumentParams(int sanctionId)
        {

            var res = await _dataDbContext.SanctionRequests
                .Where(sr => sr.Id == sanctionId)
                .Select(sr => new
                {
                    sr.Fault.Title ,
                     sr.Fault.TitleAr,
                     sr.Request_Date,
                     sr.Employee.Id,
                     sr.Employee.Cin,
                                    }).FirstOrDefaultAsync();



            return res;
        }

        public async Task<EmployeeDetailsStatistics> GetEmployeeWithStatistics( string userId)
        {
            EmployeeDetailsStatistics eds =  _mapper.Map<EmployeeDetailsStatistics>( await _dataDbContext.Users.FirstOrDefaultAsync( u => u.Id == userId));
            int faultsNum = await _dataDbContext.SanctionRequests.CountAsync(sr => sr.EmployeeId == userId && sr.validate == true ); // all sanctions that have been validated by the HR herself and belong to this employee
            int requestsNum = await _dataDbContext.SanctionRequests.CountAsync(sr => sr.EmployeeId == userId ); // all sanctions that belong to this employee
            eds.faultsNumber = faultsNum;
            eds.requestsNumber = requestsNum;
                
            return eds; 
        }
    }
}
