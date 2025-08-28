using BCtechEmployeesAPI.Dtos.Requests;
using BCtechEmployeesAPI.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BCtechEmployeesAPI.Controllers
{
    [Route("api/[controller]")]
    [Tags("Employee")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeHelper _helper;
        public EmployeeController(IEmployeeHelper helper)
        {
            _helper = helper;
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
        {
            var response = await _helper.GetEmployees();
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpGet("getEmployee")]
        public async Task<IActionResult> GetEmployee(Guid externalEmployeeId)
        {
            var response = await _helper.GetIndividual(externalEmployeeId);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateEmployeeRequestDto payload)
        {
            var response = await _helper.Create(payload);
            if(response == null)
            {
                return BadRequest();
            }
            return Ok(response);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateEmployeeRequestDto payload)
        {
            var response = await _helper.Update(payload);
            if (response == "Failed")
            {
                return BadRequest($"Code:{response} - Update Failed");
            }
            return Ok($"Code:{response} - Update Successful");
        }

        [HttpPut("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteEmployeeRequestDto payload)
        {
            var response = await _helper.Delete(payload);
            if(response == "Failed")
            {
                return BadRequest($"Code:{response} - Delete Failed");
            }
            return Ok($"Code:{response} - Delete Successful");
        }
    }
}
