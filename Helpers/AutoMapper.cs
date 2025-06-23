using MesureDisciplinaire.Entities;
using MesureDisciplinaire.Models;
using AutoMapper;

namespace MesureDisciplinaire.Helpers
{
    public class AutoMapper : Profile
    {
        public AutoMapper()
        {
            CreateMap<User, RegisterModel>();
            CreateMap<RegisterModel, User>();
            CreateMap<Entities.Employee, User>();
            CreateMap<User, Entities.Employee>();
            CreateMap<SanctionRequest, SanctionRequestModel>();
            CreateMap<SanctionRequestModel, SanctionRequest>()
                .ForMember(dest => dest.Request_Date, opt => opt.MapFrom(src => src.Request_Date));

            CreateMap<EmployeeDetailsStatistics, User>();
            CreateMap<User, EmployeeDetailsStatistics>();

            // ✅ CECI EST LE MAPPING MANQUANT
            CreateMap<Employee, EmployeeDetailsStatistics>()
                .ForMember(dest => dest.CIN, opt => opt.MapFrom(src => src.Cin))
                .ForMember(dest => dest.Hiring_Date, opt => opt.MapFrom(src => src.Hiring_Date ?? DateTime.MinValue))
                .ForMember(dest => dest.requestsNumber, opt => opt.Ignore())  // valeurs assignées manuellement
                .ForMember(dest => dest.faultsNumber, opt => opt.Ignore());
        }
    }
}
