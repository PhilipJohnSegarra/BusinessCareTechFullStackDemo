using System.ComponentModel.DataAnnotations.Schema;

namespace BCtechEmployeesAPI.Dtos.Requests
{
    public class CreateEmployeeRequestDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? MiddleName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? Position { get; set; }
    }
}
