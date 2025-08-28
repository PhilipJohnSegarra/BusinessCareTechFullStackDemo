using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BCtechEmployeesAPI.Dtos.Requests
{
    public class UpdateEmployeeRequestDto
    {
        public Guid ExternalEmployeeId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Position { get; set; }
    }
}
