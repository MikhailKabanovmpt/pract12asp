using OnlineStoreApi.Models;

namespace OnlineStoreApi.Services;

public interface ITokenService
{
    
    (string Token, DateTime ExpiresAt) CreateAccessToken(User user);
}
