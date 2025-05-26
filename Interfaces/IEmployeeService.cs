using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;

namespace MesureDisciplinaire.Interfaces
{
    public interface IEmployeeService
    {
        public Task DeleteEmployee(string id);
        public Task<string> UpdateEmployee(string id,Entities.Employee employee);
        public Task RemoveEmployee(string id);
        //public Task<string> UpdateEmployeeAccount(string id, dynamic employee);
        //public Task<string> UpdateEmployee(string id, Entities.Employee employee);
        Task<bool> AddMultipleEmployeesAsync(List<Entities.Employee> employees);
        public Task<Entities.Employee> createEmployee(Entities.Employee employee);
        public Task<Entities.Employee?> getEmployeeById(string id);
        public Task<List<Entities.Employee?>> GetEmployees();
        public Task<List<Entities.Employee>> getEmployeesByBU(string bu);
        public Task<UserAr> AddUserArs(UserAr userAr);
        public Task<UserAr> GetUserArs(string userId);
        public Task<EmployeeDetailsStatistics> GetEmployeeWithStatistics(string userId);
        public Task<object> GetDocumentParams(int sanctionId);



    }
}
