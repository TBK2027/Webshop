using GamerGear.Domain.Enums;

namespace GamerGear.Application.DTOs.Order;

public record OrderItemDto(int ProductId, string ProductName, int UnitPrice, int Quantity);
public record OrderDto(int Id, int UserId, string Username, DateTime CreatedAt,
    OrderStatus Status, int TotalPrice, List<OrderItemDto> Items);
public record UpdateOrderStatusDto(OrderStatus Status);
