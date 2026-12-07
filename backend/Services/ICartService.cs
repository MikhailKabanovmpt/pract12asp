using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface ICartService : ICrudService<CartDto, CreateCartDto, UpdateCartDto, PatchCartDto>
{
}
