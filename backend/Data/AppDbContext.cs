using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Equipment> Equipment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Автоматическое создание пользователей при миграции (Seed)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Login = "dispatcher",
                FullName = "Иванов",
                Role = "Dispatcher",
                PasswordHash = "$2a$11$8N8V6d11G9Rkk5Y1PANfou0kciJDHxzxEVZ7tIamg103hz23M06Yq"
            },
            new User
            {
                Id = 2,
                Login = "engineer",
                FullName = "Петров",
                Role = "Engineer",
                PasswordHash = "$2a$11$8N8V6d11G9Rkk5Y1PANfou0kciJDHxzxEVZ7tIamg103hz23M06Yq"
            }
        );

        // Автоматическое создание оборудования (Seed), чтобы можно было создавать заявки
        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Насос" },
            new Equipment { Id = 2, Name = "Вентиль" }
        );
    }
}