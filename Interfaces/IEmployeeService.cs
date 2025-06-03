using MesureDisciplinaire.DTOs;
using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;
using MesureDisciplinaire.Services;

namespace MesureDisciplinaire.Interfaces
{
    public interface IEmployeeService
    {
        public Task DeleteEmployee(string id);
        //Task<string> addEmployeeAccount(User user);

        //public Task<IEnumerable<Entities.Employee>> GetEmployeesWithoutAccountsAsync();
        public Task<string> UpdateEmployee(string id,Employee employee);
        public Task<User?> getEmployeeAccountById(string id);
        public Task<Employee> updateFullEmployee(AddEmployeeWithAccountDto dto);

        public Task<bool> AddMultipleEmployeesAsync(List<Entities.Employee> employees);

        public Task RemoveEmployee(string id);
        //public Task<string> UpdateEmployeeAccount(string id, dynamic employee);
        //public Task<string> UpdateEmployee(string id, Entities.Employee employee);
        public Task<Employee> createEmployee(Employee employee);
        public Task<Employee?> getEmployeeById(string id);
        public Task<List<Employee?>> GetEmployees();
        public Task<List<Employee>> getEmployeesByBU(string bu);
        public Task<UserAr> AddUserArs(UserAr userAr);
        public Task<UserAr> GetUserArs(string userId);
        public Task<EmployeeDetailsStatistics> GetEmployeeWithStatistics(string userId);
        public Task<object> GetDocumentParams(int sanctionId);

        public Task<Employee> createEmployeeAccount(Employee employee, User user);


    }
}
