using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;

namespace MesureDisciplinaire.Interfaces
{
    public interface IEmployeeService
    {
        public Task<List<Employee>> GetEmployees();
        public Task<List<Employee>> getEmployeesByBU(string bu);
        public Task<UserAr> AddUserArs(UserAr userAr);
        public Task<UserAr> GetUserArs(string userId);
        public Task<EmployeeDetailsStatistics> GetEmployeeWithStatistics(string userId);
        public Task<object> GetDocumentParams(int sanctionId);

    }
}
