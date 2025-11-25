namespace StrivoLabSubscriptionTest.API.Data;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)  { }

    public DbSet<Service> Services { get; set; }
    public DbSet<ServiceToken> ServiceTokens { get; set; } 
    public DbSet<Subscription> Subscriptions { get; set; } 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Service configuration
        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ServiceId).IsUnique();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // ServiceToken configuration
        modelBuilder.Entity<ServiceToken>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.TokenId).IsUnique();
            entity.HasOne(e => e.Service)
                  .WithMany()
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Subscription configuration
        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SubscriptionId).IsUnique();
            entity.HasIndex(e => new { e.ServiceId, e.PhoneNumber });
            entity.HasOne(e => e.Service)
                  .WithMany()
                  .HasForeignKey(e => e.ServiceId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

public static class DataSeeder
{
    public static void SeedData(ApplicationDbContext context)
    {
        if (!context.Services.Any())
        {
            var service = new Service
            {
                ServiceId = "service-001",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("DemoPassword123!"),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.Services.Add(service);
            context.SaveChanges();
        }
    }
}