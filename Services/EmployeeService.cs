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
        public async Task<List<Employee>> GetEmployees()
        {List<User> users = await _dataDbContext.Users.Where(u => u.Account_Status != "Supprimé" && !u.Deleted).ToListAsync();
            if (users.Count == 0)
            {
                return null;
            }
            return users.Select(u => _mapper.Map<Employee>(u)).ToList();
        }
        public async Task<List<Employee>> getEmployeesByBU(string bu)
        {
            List<User> users = await _dataDbContext.Users
                                       .Where(u => (u.Business_Unit == bu || u.Business_Unit == null) &&  !u.Deleted)
                                       .ToListAsync();
            if (users.Count == 0)
            {
                return null;
            }
            return users.Select(u => _mapper.Map<Employee>(u)).ToList(); ;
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
