using BCtechEmployeesAPI.Dtos;
using BCtechEmployeesAPI.Dtos.Requests;
using BCtechEmployeesAPI.Dtos.Response;

namespace BCtechEmployeesAPI.Helpers
{
    public interface IEmployeeHelper
    {
        Task<CreateEmployeeResponseDto> Create(CreateEmployeeRequestDto payload);
        Task<string> Update(UpdateEmployeeRequestDto payload);
        Task<string> Delete(DeleteEmployeeRequestDto payload);
        Task<List<EmployeeDto>> GetEmployees();
        Task<EmployeeDto> GetIndividual(Guid externalEmployeeId);
    }
}
