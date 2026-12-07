using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IOrderService : ICrudService<OrderDto, CreateOrderDto, UpdateOrderDto, PatchOrderDto>
{
}
