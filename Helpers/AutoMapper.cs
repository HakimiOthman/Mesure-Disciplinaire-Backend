using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;
using AutoMapper; 
namespace MesureDisciplinaire.Helpers
{
    public class AutoMapper : Profile 
    {
        public AutoMapper() {
            CreateMap<User, RegisterModel>();
            CreateMap<RegisterModel, User>();
            CreateMap<Entities.Employee, User>();
            CreateMap<User, Entities.Employee>();
            CreateMap<SanctionRequest, SanctionRequestModel>();
            CreateMap<SanctionRequestModel, SanctionRequest>();
            CreateMap<EmployeeDetailsStatistics, User>();
            CreateMap<User, EmployeeDetailsStatistics>();
        }

      
    }
}
