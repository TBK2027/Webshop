using GamerGear.Application.DTOs.Order;
using GamerGear.Domain.Enums;

namespace GamerGear.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(int userId, CreateOrderDto input);
    Task<List<OrderDto>> GetMyOrdersAsync(int userId);
    Task<List<OrderDto>> GetAllAsync();
    Task<OrderDto?> ChangeStatusAsync(int orderId, OrderStatus status);
}
