using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Threadline.Application;
using Threadline.Domain;
namespace Threadline.Infrastructure;
public class IdentityService(StoreDbContext db, IConfiguration configuration) : IIdentityService
{
    private readonly PasswordHasher<Customer> _hasher = new();
    public async Task<(bool Success, string Message, string? Token)> RegisterAsync(RegisterRequest request, CancellationToken ct)
    {
        var email=request.Email.Trim().ToLowerInvariant();
        if(await db.Customers.AnyAsync(x=>x.Email==email,ct)) return (false,"An account with this email already exists.",null);
        var user=new Customer { Name=request.Name.Trim(), Email=email };
        user.PasswordHash=_hasher.HashPassword(user,request.Password);
        db.Customers.Add(user);
        await db.SaveChangesAsync(ct);
        return (true,"Account created.",CreateToken(user));
    }
    public async Task<(bool Success, string Message, string? Token)> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var email=request.Email.Trim().ToLowerInvariant();
        var user=await db.Customers.FirstOrDefaultAsync(x=>x.Email==email,ct);
        if(user is null || _hasher.VerifyHashedPassword(user,user.PasswordHash,request.Password)==PasswordVerificationResult.Failed)
            return (false,"Invalid email or password.",null);
        return (true,"Signed in.",CreateToken(user));
    }
    private string CreateToken(Customer user)
    {
        var key=configuration["Jwt:Key"] ?? "DEV_ONLY_CHANGE_THIS_KEY_TO_A_LONG_RANDOM_SECRET_123456789";
        var creds=new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),SecurityAlgorithms.HmacSha256);
        var claims=new[]{new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),new Claim(ClaimTypes.Name,user.Name),new Claim(ClaimTypes.Email,user.Email),new Claim(ClaimTypes.Role,user.Role)};
        var token=new JwtSecurityToken(configuration["Jwt:Issuer"]??"Threadline",configuration["Jwt:Audience"]??"ThreadlineClient",claims,expires:DateTime.UtcNow.AddHours(2),signingCredentials:creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
