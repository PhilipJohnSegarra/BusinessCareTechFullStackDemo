using AutoMapper.Configuration.Annotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BCtechEmployeesAPI.Entities
{
    public class Employee
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid ExternalEmployeeId { get; set; } = Guid.Empty;

        [Key]
        [Ignore]
        public long EmployeeId { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? FirstName { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? LastName { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? MiddleName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? BirthDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateAdded { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? Position { get; set; }

        [Column(TypeName = "bit")]
        public bool? IsActive { get; set; } = true;
    }
}
