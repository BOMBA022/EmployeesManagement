using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Models;

namespace EmployeesManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
       //d public DbSet<Department> Departments { get; set; }
        public DbSet<Function> Functions { get; set; }
       //d public DbSet<Department> Departments { get; set; }
        //public DbSet<Function> Services { get; set; }
       //d public DbSet<Department> Departments { get; set; }
    }
}