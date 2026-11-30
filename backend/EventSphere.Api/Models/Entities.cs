namespace EventSphere.Api.Models;

public static class Roles { public const string SuperAdmin="SuperAdmin", Organiser="Organiser", Participant="Participant"; }
public enum EventStatus { Draft, Published, Cancelled, Completed }
public enum BookingStatus { Confirmed, Waitlisted, Cancelled }
public class AppUser { public int Id {get;set;} public string FullName {get;set;}=""; public string Email {get;set;}=""; public string PasswordHash {get;set;}=""; public string Role {get;set;}=Roles.Participant; public DateTime CreatedAt {get;set;}=DateTime.UtcNow; public ICollection<Booking> Bookings {get;set;}=[]; }
public class Event { public int Id {get;set;} public string Title {get;set;}=""; public string Description {get;set;}=""; public string Category {get;set;}=""; public string Venue {get;set;}=""; public DateTime StartAt {get;set;} public DateTime EndAt {get;set;} public int Capacity {get;set;} public EventStatus Status {get;set;}=EventStatus.Draft; public int CreatedById {get;set;} public AppUser? CreatedBy {get;set;} public DateTime CreatedAt {get;set;}=DateTime.UtcNow; public ICollection<Booking> Bookings {get;set;}=[]; }
public class Booking { public int Id {get;set;} public int EventId {get;set;} public Event? Event {get;set;} public int UserId {get;set;} public AppUser? User {get;set;} public BookingStatus Status {get;set;}=BookingStatus.Confirmed; public DateTime BookedAt {get;set;}=DateTime.UtcNow; public DateTime? CancelledAt {get;set;} }
