using EventSphere.Api.Data;using EventSphere.Api.DTOs;using EventSphere.Api.Models;using EventSphere.Api.Services;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;
namespace EventSphere.Api.Controllers;
[ApiController,Route("api/[controller]")] public class AuthController(AppDbContext db,TokenService tokens):ControllerBase {
 [HttpPost("register")] public async Task<IActionResult> Register(RegisterRequest r){ if(await db.Users.AnyAsync(x=>x.Email==r.Email.ToLower()))return Conflict(new{message="Email is already registered"}); var u=new AppUser{FullName=r.FullName.Trim(),Email=r.Email.ToLower().Trim(),PasswordHash=BCrypt.Net.BCrypt.HashPassword(r.Password),Role=Roles.Participant};db.Users.Add(u);await db.SaveChangesAsync();return Ok(Create(u)); }
 [HttpPost("login")] public async Task<IActionResult> Login(LoginRequest r){var u=await db.Users.FirstOrDefaultAsync(x=>x.Email==r.Email.ToLower());if(u==null||!BCrypt.Net.BCrypt.Verify(r.Password,u.PasswordHash))return Unauthorized(new{message="Invalid email or password"});return Ok(Create(u));}
 [HttpGet("me"),Microsoft.AspNetCore.Authorization.Authorize] public async Task<IActionResult> Me(){var id=int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);var u=await db.Users.FindAsync(id);return u==null?NotFound():Ok(new UserDto(u.Id,u.FullName,u.Email,u.Role));}
 private AuthResponse Create(AppUser u){var(t,e)=tokens.Create(u);return new(t,e,new(u.Id,u.FullName,u.Email,u.Role));}
}
