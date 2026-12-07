using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IOrderItemService : ICrudService<OrderItemDto, CreateOrderItemDto, UpdateOrderItemDto, PatchOrderItemDto>
{
}
