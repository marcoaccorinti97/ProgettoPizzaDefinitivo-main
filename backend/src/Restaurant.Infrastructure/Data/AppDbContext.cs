using Microsoft.EntityFrameworkCore;
using Restaurant.Domain.Entities;
using Restaurant.Domain.Enums;

namespace Restaurant.Infrastructure.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<RefreshTokenRecord> RefreshTokens => Set<RefreshTokenRecord>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<KitchenTicket> KitchenTickets => Set<KitchenTicket>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<StockItem> StockItems => Set<StockItem>();
    public DbSet<RecipeLine> RecipeLines => Set<RecipeLine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffUser>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(100).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.ToTable("Customers");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Phone).HasMaxLength(30);
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<RefreshTokenRecord>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(x => x.Token);
            entity.Property(x => x.Token).HasMaxLength(128).IsRequired();
            entity.Property(x => x.SubjectId).HasMaxLength(64).IsRequired();
            entity.Property(x => x.SubjectType).HasMaxLength(30).IsRequired();
            entity.Property(x => x.ExpiresAtUtc).IsRequired();
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.ToTable("Reservations");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerEmail).HasMaxLength(320).IsRequired();
            entity.Property(x => x.PartySize).IsRequired();
            entity.Property(x => x.StartTimeUtc).IsRequired();
            entity.Property(x => x.EndTimeUtc).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => x.ConfirmationToken).IsUnique();
            entity.HasIndex(x => new { x.RestaurantId, x.StartTimeUtc, x.EndTimeUtc });
            entity.HasOne<Customer>()
                .WithMany()
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<KitchenTicket>(entity =>
        {
            entity.ToTable("KitchenTickets");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Description).HasMaxLength(400).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).IsRequired();
            entity.HasIndex(x => new { x.RestaurantId, x.Status, x.CreatedAtUtc });
            entity.HasIndex(x => x.ReservationId);
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.ToTable("MenuItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Price).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(x => x.IsAvailable).IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).IsRequired();
            entity.HasIndex(x => new { x.RestaurantId, x.IsAvailable, x.Name });
        });

        modelBuilder.Entity<StockItem>(entity =>
        {
            entity.ToTable("StockItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.IngredientName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.OnHandQty).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(x => x.ReorderLevel).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            entity.Property(x => x.UpdatedAtUtc).IsRequired();
            entity.HasIndex(x => new { x.RestaurantId, x.IngredientName }).IsUnique();
        });

        modelBuilder.Entity<RecipeLine>(entity =>
        {
            entity.ToTable("RecipeLines");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.QuantityPerPortion).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(x => x.CreatedAtUtc).IsRequired();
            entity.HasIndex(x => new { x.RestaurantId, x.MenuItemId, x.StockItemId }).IsUnique();
            entity.HasIndex(x => x.StockItemId);
            entity.HasOne<MenuItem>()
                .WithMany()
                .HasForeignKey(x => x.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<StockItem>()
                .WithMany()
                .HasForeignKey(x => x.StockItemId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
