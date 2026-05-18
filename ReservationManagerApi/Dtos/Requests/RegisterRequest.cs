namespace ReservationManagerApi.Dtos.Requests;

/// <summary>ユーザー登録リクエスト</summary>
public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
