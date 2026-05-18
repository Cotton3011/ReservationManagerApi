namespace ReservationManagerApi.Common;

/// <summary>
/// appsettings.json の Jwt セクションに対応する設定クラス
/// </summary>
public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SecretKey { get; set; } = string.Empty;

    /// <summary>トークン有効期限（分）</summary>
    public int ExpirationMinutes { get; set; } = 60;
}
