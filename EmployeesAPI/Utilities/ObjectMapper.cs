using AutoMapper;
using BCtechEmployeesAPI.Dtos;
using BCtechEmployeesAPI.Dtos.Requests;
using BCtechEmployeesAPI.Entities;

namespace BCtechEmployeesAPI.Utilities
{
    public class ObjectMapper : Profile
    {
        public ObjectMapper() 
        { 
            CreateMap<Employee, EmployeeDto>().ReverseMap();
            CreateMap<CreateEmployeeRequestDto, Employee>().ReverseMap();
            CreateMap<DeleteEmployeeRequestDto, Employee>().ReverseMap();
            CreateMap<UpdateEmployeeRequestDto, Employee>()
            .ForMember(dest => dest.EmployeeId, opt => opt.Ignore()) // cannot update PK
            .ForMember(dest => dest.ExternalEmployeeId, opt => opt.Ignore()) // if you also never update this
            .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null)); // only update non-null properties

        }
    }
}
