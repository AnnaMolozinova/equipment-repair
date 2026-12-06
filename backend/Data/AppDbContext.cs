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

        // Автогенерация ID (Issue 2.5)
        modelBuilder.Entity<User>().Property(u => u.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<Equipment>().Property(e => e.Id).ValueGeneratedOnAdd();
        modelBuilder.Entity<Ticket>().Property(t => t.Id).ValueGeneratedOnAdd();

        // Индексы (Issue 2.4)
        modelBuilder.Entity<Ticket>().HasIndex(t => t.CreatedAt);
        modelBuilder.Entity<Ticket>().HasIndex(t => t.CreatedByUserId);
        modelBuilder.Entity<Ticket>().HasIndex(t => t.AssigneeUserId);

        // Seed данные
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Login = "dispatcher", FullName = "Иванов", Role = "Dispatcher", PasswordHash = "$2a$11$8N8V6d11G9Rkk5Y1PANfou0kciJDHxzxEVZ7tIamg103hz23M06Yq" },
            new User { Id = 2, Login = "engineer", FullName = "Петров", Role = "Engineer", PasswordHash = "$2a$11$8N8V6d11G9Rkk5Y1PANfou0kciJDHxzxEVZ7tIamg103hz23M06Yq" }
        );

        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Насос центробежный" },
            new Equipment { Id = 2, Name = "Вентиль запорный" },
            new Equipment { Id = 3, Name = "Электродвигатель асинхронный" },
            new Equipment { Id = 4, Name = "Компрессор воздушный" },
            new Equipment { Id = 5, Name = "Теплообменник пластинчатый" },
            new Equipment { Id = 6, Name = "Клапан обратный" },
            new Equipment { Id = 7, Name = "Датчик давления" },
            new Equipment { Id = 8, Name = "Частотный преобразователь" },
            new Equipment { Id = 9, Name = "Манометр" },
            new Equipment { Id = 10, Name = "Редуктор" }
        );
    }
}