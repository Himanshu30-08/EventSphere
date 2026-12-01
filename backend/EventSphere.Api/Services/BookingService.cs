using EventSphere.Api.Data;
using EventSphere.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace EventSphere.Api.Services;
public class BookingService(AppDbContext db, EmailService email) {
 public async Task<(bool ok,string message,Booking? booking)> BookAsync(int eventId,int userId) {
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
  var ev=await db.Events.FirstOrDefaultAsync(e=>e.Id==eventId);
  if(ev is null) return(false,"Event not found",null); if(ev.Status!=EventStatus.Published) return(false,"This event is not open for registration",null); if(ev.StartAt<=DateTime.UtcNow) return(false,"Registration is closed for this event",null);
  var previous=await db.Bookings.FirstOrDefaultAsync(b=>b.EventId==eventId&&b.UserId==userId);
  if(previous!=null&&previous.Status!=BookingStatus.Cancelled) return(false,"You already have an active booking for this event",null);
  var confirmed=await db.Bookings.CountAsync(b=>b.EventId==eventId&&b.Status==BookingStatus.Confirmed);
  var nextStatus=confirmed<ev.Capacity?BookingStatus.Confirmed:BookingStatus.Waitlisted;
  var booking=previous??new Booking{EventId=eventId,UserId=userId}; booking.Status=nextStatus; booking.BookedAt=DateTime.UtcNow; booking.CancelledAt=null;
  if(previous==null)db.Bookings.Add(booking);
  try { await db.SaveChangesAsync(); db.Notifications.Add(new Notification{UserId=userId,Type="Booking",Message=booking.Status==BookingStatus.Confirmed?"Your booking for "+ev.Title+" is confirmed.":"You have been added to the waitlist for "+ev.Title+"."}); await db.SaveChangesAsync(); var recipient=await db.Users.Where(u=>u.Id==userId).Select(u=>u.Email).FirstAsync(); await email.SendAsync(recipient,"EventSphere booking update",booking.Status==BookingStatus.Confirmed?"Your booking for "+ev.Title+" is confirmed.":"You are on the waitlist for "+ev.Title+"."); await tx.CommitAsync(); return(true,booking.Status==BookingStatus.Confirmed?"Booking confirmed":"Event is full; you have been added to the waitlist",booking); }
  catch(DbUpdateException){ await tx.RollbackAsync(); return(false,"Could not complete booking. Please retry",null); }
 }
 public async Task<(bool ok,string message)> CancelAsync(int bookingId,int userId,bool manager) {
  await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
  var b=await db.Bookings.Include(x=>x.Event).FirstOrDefaultAsync(x=>x.Id==bookingId);
  if(b is null)return(false,"Booking not found"); if(!manager&&b.UserId!=userId)return(false,"You cannot cancel another participant's booking"); if(b.Status==BookingStatus.Cancelled)return(false,"Booking is already cancelled");
  var freed=b.Status==BookingStatus.Confirmed; b.Status=BookingStatus.Cancelled;b.CancelledAt=DateTime.UtcNow; db.Notifications.Add(new Notification{UserId=b.UserId,Type="Cancellation",Message="Your booking for "+b.Event!.Title+" was cancelled."}); await db.SaveChangesAsync();
  var cancelledEmail=await db.Users.Where(u=>u.Id==b.UserId).Select(u=>u.Email).FirstAsync(); await email.SendAsync(cancelledEmail,"EventSphere booking cancelled","Your booking for "+b.Event!.Title+" was cancelled.");
  if(freed) { var next=await db.Bookings.Where(x=>x.EventId==b.EventId&&x.Status==BookingStatus.Waitlisted).OrderBy(x=>x.BookedAt).FirstOrDefaultAsync(); if(next!=null){next.Status=BookingStatus.Confirmed;db.Notifications.Add(new Notification{UserId=next.UserId,Type="Promotion",Message="A place is now available. Your waitlist booking for "+b.Event!.Title+" is confirmed."});await db.SaveChangesAsync();var promotedEmail=await db.Users.Where(u=>u.Id==next.UserId).Select(u=>u.Email).FirstAsync();await email.SendAsync(promotedEmail,"EventSphere waitlist update","A place is now available. Your booking for "+b.Event!.Title+" is confirmed.");} }
  await tx.CommitAsync(); return(true,"Booking cancelled"+(freed?". The next waitlisted participant was promoted if available":""));
 }
}
