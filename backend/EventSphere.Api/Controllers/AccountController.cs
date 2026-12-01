
using System.Security.Claims;
using EventSphere.Api.Data;
using EventSphere.Api.DTOs;
using EventSphere.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.Api.Controllers;

[ApiController]
[Route("api/account")]
[Authorize]
public class AccountController(AppDbContext db) : ControllerBase
{
    private bool TryGetUserId(out int userId)
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userIdClaim, out userId);
    }

    // GET: api/account/profile
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid authentication token." });

        var user = await db.Users.FindAsync(userId);

        if (user is null)
            return NotFound(new { message = "User not found." });

        return Ok(new UserDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role
        ));
    }

    // PUT: api/account/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] ProfileUpdateRequest request)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid authentication token." });

        if (request is null ||
            string.IsNullOrWhiteSpace(request.FullName))
        {
            return BadRequest(new { message = "Name is required." });
        }

        var name = request.FullName.Trim();

        if (name.Length > 100)
            return BadRequest(new { message = "Name cannot exceed 100 characters." });

        var user = await db.Users.FindAsync(userId);

        if (user is null)
            return NotFound(new { message = "User not found." });

        user.FullName = name;

        await db.SaveChangesAsync();

        return Ok(new
        {
            message = "Profile updated successfully.",
            user = new UserDto(
                user.Id,
                user.FullName,
                user.Email,
                user.Role
            )
        });
    }

    // PUT: api/account/password
    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] PasswordChangeRequest request)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized(new { message = "Invalid authentication token." });

        if (request is null ||
            string.IsNullOrWhiteSpace(request.CurrentPassword) ||
            string.IsNullOrWhiteSpace(request.NewPassword))
        {
            return BadRequest(new { message = "Both password fields are required." });
        }

        if (request.NewPassword.Length < 8)
            return BadRequest(new { message = "New password must contain at least 8 characters." });

        var user = await db.Users.FindAsync(userId);

        if (user is null)
            return NotFound(new { message = "User not found." });

        if (!BCrypt.Net.BCrypt.Verify(
                request.CurrentPassword,
                user.PasswordHash))
        {
            return BadRequest(new { message = "Current password is incorrect." });
        }

        if (request.NewPassword == request.CurrentPassword)
            return BadRequest(new { message = "Choose a different new password." });

        user.PasswordHash =
            BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

        await db.SaveChangesAsync();

        return Ok(new { message = "Password updated successfully." });
    }

    // GET: api/account/notifications
    [HttpGet("notifications")]
    public async Task<IActionResult> Notifications()
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var notifications = await db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Select(n => new
            {
                n.Id,
                n.Message,
                n.Type,
                n.CreatedAt,
                n.IsRead
            })
            .Take(50)
            .ToListAsync();

        return Ok(notifications);
    }

    // PATCH: api/account/notifications/{id}/read
    [HttpPatch("notifications/{id:int}/read")]
    public async Task<IActionResult> MarkNotificationRead(int id)
    {
        if (!TryGetUserId(out var userId))
            return Unauthorized();

        var notification = await db.Notifications
            .FirstOrDefaultAsync(n =>
                n.Id == id && n.UserId == userId);

        if (notification is null)
            return NotFound();

        notification.IsRead = true;

        await db.SaveChangesAsync();

        return NoContent();
    }
}
