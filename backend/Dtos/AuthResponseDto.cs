namespace OnlineStoreApi.Dtos;

public class AuthResponseDto
{
    public string AccessToken { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public int UserId { get; set; }
    public string Login { get; set; } = null!;
    public string Role { get; set; } = null!;
}
