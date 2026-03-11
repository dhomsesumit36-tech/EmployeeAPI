using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.Model
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }

        public DbSet<employeeMaster> employeeMaster { get; set; }
    }
}
