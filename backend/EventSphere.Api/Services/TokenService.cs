using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EventSphere.Api.Models;
using Microsoft.IdentityModel.Tokens;
namespace EventSphere.Api.Services;
public class TokenService(IConfiguration config) {
 public (string token,DateTime expires) Create(AppUser user) {
  var expires=DateTime.UtcNow.AddHours(4); var claims=new[]{new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),new Claim(ClaimTypes.Name,user.FullName),new Claim(ClaimTypes.Email,user.Email),new Claim(ClaimTypes.Role,user.Role)};
  var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)); var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
  var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],claims,expires:expires,signingCredentials:creds); return(new JwtSecurityTokenHandler().WriteToken(token),expires);
 }
}
