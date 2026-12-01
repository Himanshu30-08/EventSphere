using EventSphere.Api.Data;using EventSphere.Api.DTOs;using EventSphere.Api.Models;using EventSphere.Api.Services;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;
namespace EventSphere.Api.Controllers;
[ApiController,Route("api/[controller]")] public class AuthController(AppDbContext db,TokenService tokens,EmailService emailService):ControllerBase {
 [HttpPost("register")] public async Task<IActionResult> Register(RegisterRequest r){ if(await db.Users.AnyAsync(x=>x.Email==r.Email.ToLower()))return Conflict(new{message="Email is already registered"}); var u=new AppUser{FullName=r.FullName.Trim(),Email=r.Email.ToLower().Trim(),PasswordHash=BCrypt.Net.BCrypt.HashPassword(r.Password),Role=Roles.Participant};db.Users.Add(u);await db.SaveChangesAsync();return Ok(Create(u)); }
 [HttpPost("login")] public async Task<IActionResult> Login(LoginRequest r){var u=await db.Users.FirstOrDefaultAsync(x=>x.Email==r.Email.ToLower());if(u==null||!BCrypt.Net.BCrypt.Verify(r.Password,u.PasswordHash))return Unauthorized(new{message="Invalid email or password"});return Ok(Create(u));}
 [HttpGet("me"),Microsoft.AspNetCore.Authorization.Authorize] public async Task<IActionResult> Me(){var id=int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);var u=await db.Users.FindAsync(id);return u==null?NotFound():Ok(new UserDto(u.Id,u.FullName,u.Email,u.Role));}

 [HttpPost("forgot-password")] public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest r){
  var normalizedEmail=r.Email.Trim().ToLowerInvariant();var u=await db.Users.FirstOrDefaultAsync(x=>x.Email==normalizedEmail);
  if(u==null)return Ok(new{message="If the account exists, password reset instructions will be sent."});
  var raw=Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+','-').Replace('/','_');
  u.PasswordResetTokenHash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(raw)));
  u.PasswordResetExpiresAt=DateTime.UtcNow.AddMinutes(30);await db.SaveChangesAsync();
  await emailService.SendAsync(u.Email,"EventSphere password reset",$"Your EventSphere password reset token is: {raw}\nThis token expires in 30 minutes. If you did not request this, ignore this email.");
  var response=new Dictionary<string,object>{{"message","If the account exists, password reset instructions will be sent."}};
  if(HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment())response["developmentResetToken"]=raw;
  return Ok(response);
 }
 [HttpPost("reset-password")] public async Task<IActionResult> ResetPassword(ResetPasswordRequest r){
  var u=await db.Users.FirstOrDefaultAsync(x=>x.Email==r.Email.Trim().ToLowerInvariant());if(u==null||u.PasswordResetTokenHash==null||u.PasswordResetExpiresAt is null||u.PasswordResetExpiresAt.Value<=DateTime.UtcNow)return BadRequest(new{message="Reset token is invalid or expired."});
  var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(r.Token)));
  if(!System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(System.Text.Encoding.UTF8.GetBytes(hash),System.Text.Encoding.UTF8.GetBytes(u.PasswordResetTokenHash)))return BadRequest(new{message="Reset token is invalid or expired."});
  u.PasswordHash=BCrypt.Net.BCrypt.HashPassword(r.NewPassword);u.PasswordResetTokenHash=null;u.PasswordResetExpiresAt=null;await db.SaveChangesAsync();return Ok(new{message="Password reset successfully. You can now sign in."});
 }
 private AuthResponse Create(AppUser u){var(t,e)=tokens.Create(u);return new(t,e,new(u.Id,u.FullName,u.Email,u.Role));}
}
