namespace BCtechEmployeesAPI.Dtos.Requests
{
    public class DeleteEmployeeRequestDto
    {
        public Guid ExternalEmployeeId { get; set; }
        public bool? IsActive = false;
    }
}
