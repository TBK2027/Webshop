namespace GamerGear.Application.DTOs.Order;

public record CreateOrderDto(List<CreateOrderItemDto> Items);
public record CreateOrderItemDto(int ProductId, int Quantity);
