using EventSphere.Api.Data;
using EventSphere.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace EventSphere.Api.Services;
public class ReportService(AppDbContext db) {
 public async Task<object> GetDashboardAsync(){
  var totalEvents=await db.Events.CountAsync(); var published=await db.Events.CountAsync(e=>e.Status==EventStatus.Published); var users=await db.Users.CountAsync(); var confirmed=await db.Bookings.CountAsync(b=>b.Status==BookingStatus.Confirmed); var waitlisted=await db.Bookings.CountAsync(b=>b.Status==BookingStatus.Waitlisted);
  var recent=await db.Events.OrderByDescending(e=>e.CreatedAt).Take(6).Select(e=>new {e.Id,e.Title,e.StartAt,e.Capacity,Confirmed=db.Bookings.Count(b=>b.EventId==e.Id&&b.Status==BookingStatus.Confirmed),Status=e.Status.ToString()}).ToListAsync();
  return new{totalEvents,publishedEvents=published,totalUsers=users,confirmedBookings=confirmed,waitlistedBookings=waitlisted,recentEvents=recent};
 }
}
