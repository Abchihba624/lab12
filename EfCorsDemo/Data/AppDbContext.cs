using Microsoft.EntityFrameworkCore;
using SimpleEfCors.Models;

namespace SimpleEfCors.Data
{
    public class AppDbContext : DbContext
    {
        // Конструктор принимает опции (настраивается в Program.cs)
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Набор сущностей (таблица Products)
        public DbSet<Product> Products { get; set; } = null!;
    }
}
