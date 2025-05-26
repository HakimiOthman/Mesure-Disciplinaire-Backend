using AutoMapper;
using MesureDisciplinaire.Data;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Interfaces;
using MesureDisciplinaire.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace MesureDisciplinaire.Services
{
    public class EmployeeService : IEmployeeService
    {

        private readonly IMapper _mapper;
        private readonly DataDbContext _dataDbContext; 

        public EmployeeService(IMapper mapper, DataDbContext dataDbContext)
        {
            _mapper = mapper;
            _dataDbContext = dataDbContext;
        }
        public async Task<List<Entities.Employee>> GetEmployees()
        {
            List<Entities.Employee> employees = await _dataDbContext.Employees.Where(u => u.Account_Status != "Supprimé").ToListAsync();
            if (employees.Count == 0)
            {
                return null;
            }
            return employees.Select(u => _mapper.Map<Entities.Employee>(u)).ToList();
        }
        public async Task<Entities.Employee?> getEmployeeById(string id)
        {
            Entities.Employee? employee = await _dataDbContext.Employees.FirstOrDefaultAsync(u => u.Id == id) ;
            if (employee == null)
            {
                return null;
            }
            return employee;
        }
        public async Task<Entities.Employee> createEmployee(Entities.Employee employee)
        {
            _dataDbContext.Employees.Add(employee);
            await _dataDbContext.SaveChangesAsync();
            return employee;
        }
        public async Task DeleteEmployee(string id)
        {
            var employee = await _dataDbContext.Employees.FindAsync(id);
            Console.Write(employee);
            if (employee == null)
            {
                throw new ArgumentException("Employee not found");
            }

            _dataDbContext.Employees.Remove(employee);
            //Maybe w'll need supervisor info
            //update the supervisor value in users included
            foreach (var item in _dataDbContext.Employees.Where(u => u.SupervisorId == id))
            {
                item.SupervisorId = null;
            }
            await _dataDbContext.SaveChangesAsync();

        }
        public async Task RemoveEmployee(string id)
        {
            var employee = await _dataDbContext.Employees.FindAsync(id);
            if (employee == null)
            {
                throw new ArgumentException("User not found");
            }
            employee.Account_Status = "Supprimé";
            _dataDbContext.Employees.Update(employee);
            // Maybe w'll need supervisor info
            ////update the supervisor value in users included
            foreach (var item in _dataDbContext.Employees.Where(u => u.SupervisorId == id))
            {
                item.SupervisorId = null;
            }
            await _dataDbContext.SaveChangesAsync();

        }
        public async Task<string> UpdateEmployee(string id, Entities.Employee employee)
        {
            try
            {
                if (id != employee.Id)
                    return "User ID mismatch";

                var existingEmployee = await _dataDbContext.Employees.FindAsync(id);
                if (existingEmployee == null)
                    return "Employee not found";

                // Update fields safely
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
                existingEmployee.SupervisorId = employee.SupervisorId;
                existingEmployee.Account_Status = employee.Account_Status;
                existingEmployee.Role = employee.Role;
                existingEmployee.Status = employee.Status;
                existingEmployee.Birth_Date = employee.Birth_Date;

                // Add or remove as necessary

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
                     sr.Employee.CIN,
                     sr.Employee.userAr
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
