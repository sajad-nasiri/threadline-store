using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Threadline.Application;
using Threadline.Domain;
using Threadline.Infrastructure;
namespace Threadline.Api.Controllers;

[ApiController, Route("api/products")]
public class ProductsController(IStoreRepository repo) : ControllerBase
{
    [HttpGet] public async Task<IActionResult> Get(CancellationToken ct) => Ok(await repo.GetProductsAsync(ct));
}
[ApiController, Route("api/auth")]
public class AuthController(IIdentityService identity, StoreDbContext db) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request,CancellationToken ct)
    {
        if(string.IsNullOrWhiteSpace(request.Name)||string.IsNullOrWhiteSpace(request.Email)||string.IsNullOrWhiteSpace(request.Password)||request.Password.Length<8)
            return BadRequest(new {message="Name, valid email, and a password of at least 8 characters are required."});
        var result=await identity.RegisterAsync(request,ct);
        return result.Success?Ok(new {token=result.Token,message=result.Message}):Conflict(new {message=result.Message});
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request,CancellationToken ct)
    {
        var result=await identity.LoginAsync(request,ct);
        return result.Success?Ok(new {token=result.Token,message=result.Message}):Unauthorized(new {message=result.Message});
    }
    [Authorize, HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var id=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user=await db.Customers.FindAsync([id],ct);
        return user is null?NotFound():Ok(new {id=user.Id,name=user.Name,email=user.Email,phone=user.Phone,address=user.Address,city=user.City,postalCode=user.PostalCode,role=user.Role});
    }
    [Authorize, HttpPut("me")]
    public async Task<IActionResult> UpdateMe(UpdateProfileRequest request,CancellationToken ct)
    {
        var id=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user=await db.Customers.FindAsync([id],ct);
        if(user is null)return NotFound();
        if(string.IsNullOrWhiteSpace(request.Name))return BadRequest(new {message="Name is required."});
        user.Name=request.Name.Trim(); user.Phone=request.Phone?.Trim()??""; user.Address=request.Address?.Trim()??"";
        user.City=request.City?.Trim()??""; user.PostalCode=request.PostalCode?.Trim()??"";
        await db.SaveChangesAsync(ct);
        return Ok(new {id=user.Id,name=user.Name,email=user.Email,phone=user.Phone,address=user.Address,city=user.City,postalCode=user.PostalCode,role=user.Role});
    }
}
[ApiController, Route("api/orders"), Authorize]
public class OrdersController(IStoreRepository repo, StoreDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest request,CancellationToken ct)
    {
        if(request.Items is null || request.Items.Count==0)return BadRequest(new {message="An order must contain at least one item."});
        var customerId=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var customer=await db.Customers.FindAsync([customerId],ct);
        if(customer is null)return Unauthorized();
        var order=new StoreOrder { CustomerId=customerId, CustomerName=customer.Name, CustomerEmail=customer.Email, Status=OrderStatus.Pending };
        foreach(var item in request.Items)
        {
            if(item.Quantity<1 || !Guid.TryParse(item.ProductId,out var productId))return BadRequest(new {message="Invalid order item."});
            var product=await db.Products.FirstOrDefaultAsync(p=>p.Id==productId && p.IsActive,ct);
            if(product is null)return BadRequest(new {message="A selected product is no longer available."});
            if(!product.Sizes.Contains(item.Size))return BadRequest(new {message=$"Invalid size for {product.Name}."});
            order.Items.Add(new OrderItem { ProductId=product.Id.ToString(), ProductName=product.Name, Quantity=item.Quantity, UnitPrice=product.Price, Size=item.Size });
        }
        order.Total=order.Items.Sum(i=>i.UnitPrice*i.Quantity);
        var saved=await repo.CreateOrderAsync(order,ct);
        return Created($"/api/orders/{saved.Id}",new {id=saved.Id,status=saved.Status.ToString(),total=saved.Total,createdAtUtc=saved.CreatedAtUtc});
    }
    [HttpGet("mine")]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var id=Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await repo.GetCustomerOrdersAsync(id,ct));
    }
    [HttpGet, Authorize(Roles="Admin")]
    public async Task<IActionResult> Get(CancellationToken ct)=>Ok(await repo.GetOrdersAsync(ct));
    [HttpPatch("{id:guid}/status"), Authorize(Roles="Admin")]
    public async Task<IActionResult> UpdateStatus(Guid id,UpdateOrderStatusRequest request,CancellationToken ct)
    {
        if(!Enum.IsDefined(request.Status))return BadRequest(new {message="Invalid order status."});
        var order=await repo.GetOrderAsync(id,ct); if(order is null)return NotFound();
        order.Status=request.Status; await repo.SaveChangesAsync(ct);
        return Ok(new {id=order.Id,status=order.Status.ToString()});
    }
}
[ApiController, Route("api/admin/products"), Authorize(Roles="Admin")]
public class AdminProductsController(StoreDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)=>Ok(await db.Products.OrderByDescending(p=>p.CreatedAtUtc).ToListAsync(ct));
    [HttpPost]
    public async Task<IActionResult> Create(Product product,CancellationToken ct)
    {
        product.Id=Guid.NewGuid(); product.CreatedAtUtc=DateTime.UtcNow;
        db.Products.Add(product); await db.SaveChangesAsync(ct);
        return Created($"/api/products/{product.Id}",product);
    }
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id,Product input,CancellationToken ct)
    {
        var product=await db.Products.FirstOrDefaultAsync(p=>p.Id==id,ct);if(product is null)return NotFound();
        product.Name=input.Name;product.Slug=input.Slug;product.Description=input.Description;product.Category=input.Category;product.Price=input.Price;product.OldPrice=input.OldPrice;product.Color=input.Color;product.ImageUrl=input.ImageUrl;product.Sizes=input.Sizes;product.IsActive=input.IsActive;
        await db.SaveChangesAsync(ct);return Ok(product);
    }
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id,CancellationToken ct)
    {
        var product=await db.Products.FindAsync([id],ct);if(product is null)return NotFound();
        product.IsActive=false;await db.SaveChangesAsync(ct);return NoContent();
    }
}
