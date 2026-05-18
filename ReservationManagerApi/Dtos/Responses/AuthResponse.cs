namespace ReservationManagerApi.Dtos.Responses;

/// <summary>ログイン成功時のレスポンス</summary>
public class AuthResponse
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }
}
