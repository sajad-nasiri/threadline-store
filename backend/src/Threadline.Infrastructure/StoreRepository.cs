using Microsoft.EntityFrameworkCore;
using Threadline.Application;
using Threadline.Domain;
namespace Threadline.Infrastructure;
public class StoreRepository(StoreDbContext db) : IStoreRepository
{
    public Task<List<Product>> GetProductsAsync(CancellationToken ct) => db.Products.Where(p => p.IsActive).OrderByDescending(p => p.CreatedAtUtc).ToListAsync(ct);
    public async Task<StoreOrder> CreateOrderAsync(StoreOrder order, CancellationToken ct) { db.Orders.Add(order); await db.SaveChangesAsync(ct); return order; }
    public Task<List<StoreOrder>> GetOrdersAsync(CancellationToken ct) => db.Orders.Include(o=>o.Items).OrderByDescending(o=>o.CreatedAtUtc).ToListAsync(ct);
    public Task<List<StoreOrder>> GetCustomerOrdersAsync(Guid customerId, CancellationToken ct) => db.Orders.Include(o=>o.Items).Where(o=>o.CustomerId==customerId).OrderByDescending(o=>o.CreatedAtUtc).ToListAsync(ct);
    public Task<StoreOrder?> GetOrderAsync(Guid id, CancellationToken ct) => db.Orders.Include(o=>o.Items).FirstOrDefaultAsync(o=>o.Id==id,ct);
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
