using BCtechEmployeesAPI.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace BCtechEmployeesAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) {}
        public DbSet<Employee> Employees { get; set; }
    }
}
