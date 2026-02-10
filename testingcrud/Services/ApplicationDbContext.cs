using Microsoft.EntityFrameworkCore;
using testingcrud.Models;

namespace testingcrud.Services
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Product> Products {  get; set; }
    }
}
