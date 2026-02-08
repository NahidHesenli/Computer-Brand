using Microsoft.EntityFrameworkCore;
using ComputerBrand.Models;

namespace ComputerBrand.Data
{
    public class ApplicationDBContext:DbContext
    {
        public ApplicationDBContext(DbContextOptions option): base(option)
        {
            
        }
        public DbSet<Computer> Computers { get; set; }
        public DbSet<Brand> Brands { get; set; }
    }
}
