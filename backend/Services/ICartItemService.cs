using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface ICartItemService : ICrudService<CartItemDto, CreateCartItemDto, UpdateCartItemDto, PatchCartItemDto>
{
}
