using AutoMapper;
using Microsoft.AspNetCore.Identity;
using OnlineStoreApi.Auth;
using OnlineStoreApi.Common;
using OnlineStoreApi.Dtos;
using OnlineStoreApi.Models;
using OnlineStoreApi.Repositories;

namespace OnlineStoreApi.Services;

public class AuthService : IAuthService
{
    private const string InvalidCredentials = "Неверный логин или пароль.";

    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _tokens;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository users,
        IRoleRepository roles,
        IPasswordHasher<User> hasher,
        ITokenService tokens,
        IMapper mapper)
    {
        _users = users;
        _roles = roles;
        _hasher = hasher;
        _tokens = tokens;
        _mapper = mapper;
    }

    public async Task<ServiceResult<UserDto>> RegisterAsync(RegisterDto dto)
    {
        if (await _users.LoginExistsAsync(dto.Login))
        {
            return ServiceResult<UserDto>.Fail(ServiceResult.Conflict("Пользователь с таким логином уже существует."));
        }

        
        var role = await _roles.GetByNameAsync(AppRoles.User);
        if (role == null)
        {
            return ServiceResult<UserDto>.Fail(ServiceResult.Invalid($"В базе нет роли «{AppRoles.User}»."));
        }

        var user = new User
        {
            Login = dto.Login,
            RoleId = role.Id,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        _users.Add(user);

        try
        {
            await _users.SaveChangesAsync();
        }
        catch (DataConflictException)
        {
            return ServiceResult<UserDto>.Fail(ServiceResult.Conflict("Пользователь с таким логином уже существует."));
        }

        var created = await _users.GetByIdAsync(user.Id);
        return ServiceResult<UserDto>.Success(_mapper.Map<UserDto>(created!));
    }

    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByLoginAsync(dto.Login);

        
        if (user == null || !user.IsActive || !await VerifyPasswordAsync(user, dto.Password))
        {
            return ServiceResult<AuthResponseDto>.Fail(ServiceResult.Unauthorized(InvalidCredentials));
        }

        var (token, expiresAt) = _tokens.CreateAccessToken(user);
        return ServiceResult<AuthResponseDto>.Success(new AuthResponseDto
        {
            AccessToken = token,
            ExpiresAt = expiresAt,
            UserId = user.Id,
            Login = user.Login,
            Role = user.Role.Name
        });
    }

    private async Task<bool> VerifyPasswordAsync(User user, string password)
    {
        PasswordVerificationResult result;
        try
        {
            result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        }
        catch (FormatException)
        {
            
            return false;
        }

        if (result == PasswordVerificationResult.Failed)
        {
            return false;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, password);
            try
            {
                await _users.SaveChangesAsync();
            }
            catch (DataConflictException)
            {
                
            }
        }

        return true;
    }
}
