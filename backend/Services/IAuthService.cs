using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;

namespace OnlineStoreApi.Services;

public interface IAuthService
{
    Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto);
    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);
}
