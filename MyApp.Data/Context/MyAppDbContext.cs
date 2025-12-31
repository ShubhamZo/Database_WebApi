using Microsoft.EntityFrameworkCore;
using MyApp.Models.Entities;

namespace MyApp.Data.Context
{
    public class MyAppDbContext : DbContext
    {
        public MyAppDbContext(DbContextOptions<MyAppDbContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; } = null!;
    }
}
