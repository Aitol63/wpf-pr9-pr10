using Microsoft.EntityFrameworkCore;

namespace Shop
{
    // Подключение к базе данных через Entity Framework
    public class ShopContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Строка подключения к SQL Server.
            // Если у вас другой сервер (например .\SQLEXPRESS) — поменяйте Server=...
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ShopDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
