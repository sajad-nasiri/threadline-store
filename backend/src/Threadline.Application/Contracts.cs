using Threadline.Domain;
namespace Threadline.Application;
public record CreateOrderItem(string ProductId, int Quantity, string Size);
public record CreateOrderRequest(List<CreateOrderItem> Items);
public record RegisterRequest(string Name, string Email, string Password);
public record LoginRequest(string Email, string Password);
public record UpdateOrderStatusRequest(OrderStatus Status);
public record UpdateProfileRequest(string Name, string Phone, string Address, string City, string PostalCode);
public interface IStoreRepository
{
    Task<List<Product>> GetProductsAsync(CancellationToken ct);
    Task<StoreOrder> CreateOrderAsync(StoreOrder order, CancellationToken ct);
    Task<List<StoreOrder>> GetOrdersAsync(CancellationToken ct);
    Task<List<StoreOrder>> GetCustomerOrdersAsync(Guid customerId, CancellationToken ct);
    Task<StoreOrder?> GetOrderAsync(Guid id, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
public interface IIdentityService
{
    Task<(bool Success, string Message, string? Token)> RegisterAsync(RegisterRequest request, CancellationToken ct);
    Task<(bool Success, string Message, string? Token)> LoginAsync(LoginRequest request, CancellationToken ct);
}
