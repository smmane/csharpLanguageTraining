using Microsoft.EntityFrameworkCore;
namespace productManager;

public class ProductContext : DbContext
{
          public ProductContext(DbContextOptions<ProductContext> options) : base(options) { }
          //public DbSet<Product> Products { get; set; }
          public DbSet<Product> Products => Set<Product>();
}
