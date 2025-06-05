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
            CreateMap<SanctionRequestModel, SanctionRequest>()
                .ForMember(dest => dest.Request_Date, opt => opt.MapFrom(src => src.Request_Date)); CreateMap<EmployeeDetailsStatistics, User>();
            CreateMap<User, EmployeeDetailsStatistics>();
        }

      
    }
}
