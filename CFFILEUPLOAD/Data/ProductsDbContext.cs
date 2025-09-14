using CFFILEUPLOAD.Models;
using Microsoft.EntityFrameworkCore;
namespace CFFILEUPLOAD.Data
{
    public class ProductsDbContext : DbContext
    {
        public ProductsDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Product> Products { get; set; }

    }
}
