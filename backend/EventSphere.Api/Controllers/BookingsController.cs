
using System.Security.Claims;
using EventSphere.Api.Data;
using EventSphere.Api.DTOs;
using EventSphere.Api.Models;
using EventSphere.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(
    AppDbContext db,
    BookingService service
) : ControllerBase
{
    private int UserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("{eventId:int}")]
    public async Task<IActionResult> Book(int eventId)
    {
        var result = await service.BookAsync(eventId, UserId);

        return result.ok
            ? Ok(new
            {
                message = result.message,
                bookingId = result.booking!.Id,
                status = result.booking.Status.ToString()
            })
            : BadRequest(new { message = result.message });
    }

    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        var list = await db.Bookings
            .Include(b => b.Event)
            .Where(b => b.UserId == UserId)
            .OrderByDescending(b => b.BookedAt)
            .Select(b => new BookingDto(
                b.Id,
                b.EventId,
                b.Event!.Title,
                b.Event.StartAt,
                b.Status.ToString(),
                b.BookedAt
            ))
            .ToListAsync();

        return Ok(list);
    }

    [HttpGet("event/{eventId:int}")]
    [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Organiser)]
    public async Task<IActionResult> ForEvent(int eventId)
    {
        var q = db.Bookings
            .Include(b => b.User)
            .Where(b => b.EventId == eventId);

        if (!User.IsInRole(Roles.SuperAdmin))
        {
            var ev = await db.Events.FindAsync(eventId);

            if (ev == null)
                return NotFound();

            if (ev.CreatedById != UserId)
                return Forbid();
        }

        return Ok(await q
            .OrderBy(b => b.BookedAt)
            .Select(b => new
            {
                b.Id,
                b.Status,
                b.BookedAt,
                participant = b.User!.FullName,
                email = b.User.Email,
                attended = b.Attended,
                attendanceMarkedAt = b.AttendanceMarkedAt
            })
            .ToListAsync());
    }

    [HttpPatch("{id:int}/attendance")]
    [Authorize(Roles = Roles.SuperAdmin + "," + Roles.Organiser)]
    public async Task<IActionResult> MarkAttendance(
        int id,
        AttendanceUpdateRequest request)
    {
        var booking = await db.Bookings
            .Include(b => b.Event)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound();

        if (!User.IsInRole(Roles.SuperAdmin) &&
            booking.Event!.CreatedById != UserId)
            return Forbid();

        if (booking.Status != BookingStatus.Confirmed)
            return BadRequest(new
            {
                message = "Only confirmed bookings can be marked for attendance."
            });

        if (booking.Event!.EndAt > DateTime.UtcNow)
            return BadRequest(new
            {
                message = "Attendance can be marked after the event has ended."
            });

        booking.Attended = request.Attended;
        booking.AttendanceMarkedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();

        return Ok(new
        {
            booking.Id,
            booking.Attended,
            booking.AttendanceMarkedAt
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Cancel(int id)
    {
        var isAdmin = User.IsInRole(Roles.SuperAdmin);
        var isOrganiser = User.IsInRole(Roles.Organiser);
        var isManager = isAdmin || isOrganiser;

        if (isOrganiser && !isAdmin)
        {
            var booking = await db.Bookings
                .Include(b => b.Event)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (booking == null)
                return NotFound();

            // An organiser can always cancel their own booking.
            // To cancel another participant's booking, they must
            // have created the event.
            if (booking.UserId != UserId &&
                booking.Event!.CreatedById != UserId)
                return Forbid();
        }

        var result = await service.CancelAsync(
            id,
            UserId,
            isManager
        );

        return result.ok
            ? Ok(new { message = result.message })
            : BadRequest(new { message = result.message });
    }
}
