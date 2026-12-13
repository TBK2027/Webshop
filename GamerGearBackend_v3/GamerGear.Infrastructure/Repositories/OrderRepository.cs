using GamerGear.Domain.Entities;
using GamerGear.Domain.Repositories;
using GamerGear.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GamerGear.Infrastructure.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    private IQueryable<Order> FullOrders() => context.Orders
        .Include(order => order.User)
        .Include(order => order.Items);

    public Task<List<Order>> GetAllAsync() =>
        FullOrders().AsNoTracking().OrderByDescending(order => order.CreatedAt).ToListAsync();

    public Task<List<Order>> GetByUserIdAsync(int userId) =>
        FullOrders().AsNoTracking().Where(order => order.UserId == userId)
            .OrderByDescending(order => order.CreatedAt).ToListAsync();

    public Task<Order?> GetByIdAsync(int id) => FullOrders().FirstOrDefaultAsync(order => order.Id == id);

    public async Task AddAsync(Order order)
    {
        context.Orders.Add(order);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        await context.SaveChangesAsync();
    }
}
