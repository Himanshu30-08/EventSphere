using EventSphere.Api.Data;
using EventSphere.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Services;

public sealed class EventReminderService(IServiceScopeFactory scopeFactory, ILogger<EventReminderService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try { await CreateReminders(stoppingToken); }
            catch (Exception ex) { logger.LogError(ex, "Event reminder job failed."); }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CreateReminders(CancellationToken token)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var email = scope.ServiceProvider.GetRequiredService<EmailService>();
        var now = DateTime.UtcNow;
        var upcoming = await db.Events.Where(e => e.Status == EventStatus.Published && e.StartAt > now && e.StartAt <= now.AddHours(24)).ToListAsync(token);
        foreach (var ev in upcoming)
        {
            var bookings = await db.Bookings.Where(b => b.EventId == ev.Id && b.Status == BookingStatus.Confirmed).ToListAsync(token);
            foreach (var booking in bookings)
            {
                var marker = $"Reminder for event #{ev.Id}:";
                var alreadySent = await db.Notifications.AnyAsync(n => n.UserId == booking.UserId && n.Type == "Reminder" && n.Message.StartsWith(marker), token);
                if (!alreadySent) { db.Notifications.Add(new Notification { UserId = booking.UserId, Type = "Reminder", Message = $"Reminder for event #{ev.Id}: {ev.Title} starts within 24 hours." }); var address = await db.Users.Where(u => u.Id == booking.UserId).Select(u => u.Email).FirstAsync(token); await email.SendAsync(address, "EventSphere event reminder", $"Reminder: {ev.Title} starts within 24 hours."); }
            }
        }
        await db.SaveChangesAsync(token);
    }
}
