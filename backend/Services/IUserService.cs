using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IUserService : ICrudService<UserDto, CreateUserDto, UpdateUserDto, PatchUserDto>
{
}
