using GamerGear.Application.DTOs.Order;
using GamerGear.Application.Interfaces;
using GamerGear.Domain.Entities;
using GamerGear.Domain.Enums;
using GamerGear.Domain.Repositories;

namespace GamerGear.Application.Services;

public class OrderService(IOrderRepository orders, IProductRepository products) : IOrderService
{
    private static OrderDto Map(Order order) => new(
        order.Id, order.UserId, order.User.Username, order.CreatedAt, order.Status,
        order.TotalPrice,
        order.Items.Select(item => new OrderItemDto(item.ProductId, item.ProductName, item.UnitPrice, item.Quantity)).ToList());

    public async Task<OrderDto> CreateAsync(int userId, CreateOrderDto input)
    {
        if (input.Items is null || input.Items.Count == 0)
            throw new ArgumentException("A kosár üres.");
        if (input.Items.Any(item => item.Quantity < 1 || item.Quantity > 99 || item.ProductId <= 0))
            throw new ArgumentException("Érvénytelen termék vagy mennyiség.");

        var orderItems = new List<OrderItem>();
        foreach (var requested in input.Items)
        {
            var product = await products.GetByIdAsync(requested.ProductId);
            if (product is null) throw new ArgumentException($"A(z) {requested.ProductId}. termék már nem elérhető.");
            orderItems.Add(new OrderItem(product.Id, product.Name, product.Price, requested.Quantity));
        }

        var order = new Order(userId, orderItems);
        await orders.AddAsync(order);
        var created = await orders.GetByIdAsync(order.Id);
        return Map(created!);
    }

    public async Task<List<OrderDto>> GetMyOrdersAsync(int userId) =>
        (await orders.GetByUserIdAsync(userId)).Select(Map).ToList();

    public async Task<List<OrderDto>> GetAllAsync() =>
        (await orders.GetAllAsync()).Select(Map).ToList();

    public async Task<OrderDto?> ChangeStatusAsync(int orderId, OrderStatus status)
    {
        var order = await orders.GetByIdAsync(orderId);
        if (order is null) return null;
        order.ChangeStatus(status);
        await orders.UpdateAsync(order);
        return Map(order);
    }
}
