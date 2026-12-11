using Microsoft.EntityFrameworkCore;
using backend.Models;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<RequestStatus> RequestStatuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasOne(u => u.Role).WithMany().HasForeignKey(u => u.RoleId);
        modelBuilder.Entity<Ticket>().HasOne(t => t.Status).WithMany().HasForeignKey(t => t.StatusId);
        modelBuilder.Entity<Ticket>().HasOne(t => t.Equipment).WithMany().HasForeignKey(t => t.EquipmentId);
        modelBuilder.Entity<Ticket>().HasOne(t => t.CreatedBy).WithMany().HasForeignKey(t => t.CreatedByUserId);
        modelBuilder.Entity<Ticket>().HasOne(t => t.Assignee).WithMany().HasForeignKey(t => t.AssigneeUserId);

        // Начальные данные
        modelBuilder.Entity<UserRole>().HasData(
            new UserRole { Id = 1, Name = "Dispatcher" },
            new UserRole { Id = 2, Name = "Engineer" },
            new UserRole { Id = 3, Name = "Manager" }
        );

        modelBuilder.Entity<RequestStatus>().HasData(
            new RequestStatus { Id = 1, Code = "New", Name = "Новая" },
            new RequestStatus { Id = 2, Code = "InProgress", Name = "В работе" },
            new RequestStatus { Id = 3, Code = "Closed", Name = "Закрыта" },
            new RequestStatus { Id = 4, Code = "Cancelled", Name = "Отменена" }
        );

        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "Станок фрезерный" },
            new Equipment { Id = 2, Name = "Насос водяной" },
            new Equipment { Id = 3, Name = "Вентиль запорный" }
        );
    }
}