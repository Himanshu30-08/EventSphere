using EventSphere.Api.Data;using EventSphere.Api.DTOs;using EventSphere.Api.Models;using EventSphere.Api.Services;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;
namespace EventSphere.Api.Controllers;
[ApiController,Route("api/[controller]"),Authorize(Roles=Roles.SuperAdmin)] public class AdminController(AppDbContext db,ReportService reports):ControllerBase {
 [HttpGet("dashboard")] public async Task<IActionResult> Dashboard()=>Ok(await reports.GetDashboardAsync());
 [HttpGet("users")] public async Task<IActionResult> Users()=>Ok(await db.Users.OrderBy(u=>u.FullName).Select(u=>new UserDto(u.Id,u.FullName,u.Email,u.Role)).ToListAsync());
 [HttpPut("users/{id:int}/role")] public async Task<IActionResult> SetRole(int id,UserRoleRequest r){if(!new[]{Roles.SuperAdmin,Roles.Organiser,Roles.Participant}.Contains(r.Role))return BadRequest(new{message="Invalid role"});var u=await db.Users.FindAsync(id);if(u==null)return NotFound();u.Role=r.Role;await db.SaveChangesAsync();return Ok(new UserDto(u.Id,u.FullName,u.Email,u.Role));}
 [HttpGet("reports/attendance")] public async Task<IActionResult> Attendance(){var rows=await db.Events.OrderBy(e=>e.StartAt).Select(e=>new{eventId=e.Id,eventTitle=e.Title,e.StartAt,e.Capacity,confirmed=db.Bookings.Count(b=>b.EventId==e.Id&&b.Status==BookingStatus.Confirmed),waitlisted=db.Bookings.Count(b=>b.EventId==e.Id&&b.Status==BookingStatus.Waitlisted),cancelled=db.Bookings.Count(b=>b.EventId==e.Id&&b.Status==BookingStatus.Cancelled)}).ToListAsync();return Ok(rows);}
}
