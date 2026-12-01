
using EventSphere.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Data;

public class AppDbContext(
    DbContextOptions<AppDbContext> options
) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();

    public DbSet<Event> Events => Set<Event>();

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<Notification>().Property(x => x.Message).HasMaxLength(500);
        b.Entity<Notification>().Property(x => x.Type).HasMaxLength(50);

        b.Entity<Notification>()
            .HasOne(x => x.User).WithMany(x => x.Notifications)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<AppUser>()
            .HasIndex(x => x.Email)
            .IsUnique();

        b.Entity<Booking>()
            .HasIndex(x => new { x.EventId, x.UserId })
            .IsUnique();

        b.Entity<Booking>()
            .HasOne(x => x.Event)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.EventId)
            .OnDelete(DeleteBehavior.Cascade);

        b.Entity<Booking>()
            .HasOne(x => x.User)
            .WithMany(x => x.Bookings)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<Event>()
            .HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync())
        {
            return;
        }

        db.Users.AddRange(
            new AppUser
            {
                FullName = "System Administrator",
                Email = "admin@eventsphere.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = Roles.SuperAdmin
            },
            new AppUser
            {
                FullName = "Event Organiser",
                Email = "organiser@eventsphere.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Organiser@123"),
                Role = Roles.Organiser
            },
            new AppUser
            {
                FullName = "Demo Participant",
                Email = "participant@eventsphere.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Participant@123"),
                Role = Roles.Participant
            }
        );

        await db.SaveChangesAsync();
    }
}
