using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Threadline.Application;
using Threadline.Domain;
using Threadline.Infrastructure;
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://localhost:5080");
builder.Services.AddControllers().AddJsonOptions(o=>o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => options.AddPolicy("frontend", p => p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddDbContext<StoreDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IStoreRepository, StoreRepository>();
builder.Services.AddScoped<IIdentityService, IdentityService>();
var jwtKey=builder.Configuration["Jwt:Key"] ?? "DEV_ONLY_CHANGE_THIS_KEY_TO_A_LONG_RANDOM_SECRET_123456789";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuer=true, ValidIssuer=builder.Configuration["Jwt:Issuer"]??"Threadline",
        ValidateAudience=true, ValidAudience=builder.Configuration["Jwt:Audience"]??"ThreadlineClient",
        ValidateIssuerSigningKey=true, IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateLifetime=true, ClockSkew=TimeSpan.FromSeconds(30)
    };
});
builder.Services.AddAuthorization();
var app=builder.Build();
app.UseCors("frontend");
app.UseSwagger(); app.UseSwaggerUI();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers();
using(var scope=app.Services.CreateScope())
{
    var db=scope.ServiceProvider.GetRequiredService<StoreDbContext>();
    await db.Database.EnsureCreatedAsync();
    var adminEmail=builder.Configuration["Admin:Email"]??"admin@threadline.local";
    var adminPassword=builder.Configuration["Admin:Password"]??"Admin123!";
    if(!await db.Customers.AnyAsync(x=>x.Email==adminEmail.ToLower()))
    {
        var hasher=new Microsoft.AspNetCore.Identity.PasswordHasher<Customer>();
        var admin=new Customer{Name="THREADLINE Admin",Email=adminEmail.ToLower(),Role="Admin"};
        admin.PasswordHash=hasher.HashPassword(admin,adminPassword);
        db.Customers.Add(admin); await db.SaveChangesAsync();
    }
}
app.Run();
