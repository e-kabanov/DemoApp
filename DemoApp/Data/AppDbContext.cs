namespace DemoApp.Data;

using Microsoft.EntityFrameworkCore;
using DemoApp.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Manufacturer> Manufacturers => Set<Manufacturer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<PickupPoint> PickupPoints => Set<PickupPoint>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // User
        mb.Entity<User>().HasIndex(u => u.Login).IsUnique();

        // Product: PK = Article
        mb.Entity<Product>().HasKey(p => p.Article);

        // OrderItem: составной ключ
        mb.Entity<OrderItem>().HasKey(oi => new { oi.OrderId, oi.ProductArticle });

        // Связи
        mb.Entity<Order>()
          .HasMany(o => o.Items)
          .WithOne(i => i.Order)
          .HasForeignKey(i => i.OrderId)
          .OnDelete(DeleteBehavior.Cascade);

        mb.Entity<OrderItem>()
          .HasOne(i => i.Product)
          .WithMany(p => p.OrderItems)
          .HasForeignKey(i => i.ProductArticle)
          .OnDelete(DeleteBehavior.Restrict);

        // Сиды
        mb.Entity<Role>().HasData(
            new Role { Id = 1, Name = "client" },
            new Role { Id = 2, Name = "admin" }
        );

        mb.Entity<OrderStatus>().HasData(
            new OrderStatus { Id = 1, Name = "Новый" },
            new OrderStatus { Id = 2, Name = "В обработке" },
            new OrderStatus { Id = 3, Name = "Доставлен" },
            new OrderStatus { Id = 4, Name = "Отменён" }
        );

        mb.Entity<Unit>().HasData(
            new Unit { Id = 1, Name = "шт." },
            new Unit { Id = 2, Name = "пара" }
        );

        mb.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Кроссовки" },
            new Category { Id = 2, Name = "Ботинки" },
            new Category { Id = 3, Name = "Туфли" }
        );

        mb.Entity<Manufacturer>().HasData(
            new Manufacturer { Id = 1, Name = "Nike" },
            new Manufacturer { Id = 2, Name = "Adidas" }
        );

        mb.Entity<Supplier>().HasData(
            new Supplier { Id = 1, Name = "ООО Поставщик" }
        );

        mb.Entity<PickupPoint>().HasData(
            new PickupPoint { Id = 1, Address = "г. Москва, ул. Ленина, 1" },
            new PickupPoint { Id = 2, Address = "г. Санкт-Петербург, Невский пр., 10" }
        );
    }
}