using AutoMapper;
using BCtechEmployeesAPI.Data;
using BCtechEmployeesAPI.Dtos;
using BCtechEmployeesAPI.Dtos.Requests;
using BCtechEmployeesAPI.Dtos.Response;
using BCtechEmployeesAPI.Entities;
using BCtechEmployeesAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Internal;

namespace BCtechEmployeesAPI.Helpers
{
    public class EmployeeHelper : BaseRepository<Employee>, IEmployeeHelper
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        public EmployeeHelper(ApplicationDbContext dbContext, IMapper mapper) : base(dbContext)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task<CreateEmployeeResponseDto> Create(CreateEmployeeRequestDto payload)
        {
            try
            {
                var employee = _mapper.Map<Employee>(payload);
                employee.ExternalEmployeeId = Guid.NewGuid();
                employee.DateAdded = DateTime.UtcNow;
                employee.IsActive = true;

                var createdEmployee = await AddAsync(employee);
                var result = _mapper.Map<CreateEmployeeResponseDto>(_mapper.Map<EmployeeDto>(createdEmployee));

                return result;
            }
            catch (Exception ex)
            {
                return new CreateEmployeeResponseDto();
            }
        }

        public async Task<string> Update(UpdateEmployeeRequestDto payload)
        {
            try
            {
                var oldEntity = await GetAsync(employee => employee.ExternalEmployeeId.Equals(payload.ExternalEmployeeId));

                var newEntity = _mapper.Map(payload, oldEntity);

                await _dbContext.SaveChangesAsync();
                return "Success";
            }
            catch(Exception ex)
            {
                return $"Failed\n{ex}";
            }
        }

        public async Task<string> Delete(DeleteEmployeeRequestDto payload)
        {
            try
            {
                var oldEntity = await GetAsync(employee => employee.ExternalEmployeeId.Equals(payload.ExternalEmployeeId));

                var newEntity = _mapper.Map(payload, oldEntity);

                await _dbContext.SaveChangesAsync();
                return "Success";
            }
            catch (Exception ex)
            {
                return $"Failed\n{ex}";
            }
        }

        public async Task<List<EmployeeDto>> GetEmployees()
        {
            try
            {
                List<EmployeeDto> listResult = new();
                var employees = await GetAll(filter: emp => emp.IsActive.Equals(true),order: emp => emp.LastName!);
                foreach (var employee in employees)
                {
                    var dto = _mapper.Map<EmployeeDto>(employee);
                    listResult.Add(dto);
                }
                return listResult;
            }
            catch
            {
                return new List<EmployeeDto>();
            }
        }

        public async Task<EmployeeDto> GetIndividual(Guid externalEmployeeId)
        {
            try
            {
                var employee = await GetAsync(emp => emp.ExternalEmployeeId.Equals(externalEmployeeId) && emp.IsActive.Equals(true));
                var result = _mapper.Map<EmployeeDto>(employee);
                return result;
            }
            catch
            {
                return new EmployeeDto();
            }
        }

    }

    public static class ErrorMessages
    {
        public const string NotFound = "Employee not found";
    }
}
