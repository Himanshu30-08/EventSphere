using System.ComponentModel.DataAnnotations;
namespace EventSphere.Api.DTOs;
public record RegisterRequest([Required,MaxLength(100)] string FullName,[Required,EmailAddress] string Email,[Required,MinLength(8)] string Password);
public record LoginRequest([Required,EmailAddress] string Email,[Required] string Password);
public record UserDto(int Id,string FullName,string Email,string Role);
public record AuthResponse(string Token,DateTime ExpiresAt,UserDto User);
public record EventRequest([Required,MaxLength(150)] string Title,[Required,MaxLength(4000)] string Description,[Required] string Category,[Required] string Venue,DateTime StartAt,DateTime EndAt,[Range(1,100000)] int Capacity);
public record EventDto(int Id,string Title,string Description,string Category,string Venue,DateTime StartAt,DateTime EndAt,int Capacity,int ConfirmedCount,int WaitlistCount,string Status);
public record BookingDto(int Id,int EventId,string EventTitle,DateTime EventStartAt,string Status,DateTime BookedAt);
public record UserRoleRequest([Required] string Role);

public record ProfileUpdateRequest([Required,MaxLength(100)] string FullName);
public record PasswordChangeRequest([Required] string CurrentPassword,[Required,MinLength(8)] string NewPassword);
public record AttendanceUpdateRequest(bool Attended);

public record ForgotPasswordRequest([Required,EmailAddress] string Email);
public record ResetPasswordRequest([Required,EmailAddress] string Email,[Required] string Token,[Required,MinLength(8)] string NewPassword);
