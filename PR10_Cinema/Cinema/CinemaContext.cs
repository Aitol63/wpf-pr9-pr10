using Microsoft.EntityFrameworkCore;

namespace Cinema
{
    // Подключение к базе данных через Entity Framework
    public class CinemaContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Hall> Halls { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Строка подключения к SQL Server.
            // Если у вас другой сервер (например .\SQLEXPRESS) — поменяйте Server=...
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=CinemaDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
