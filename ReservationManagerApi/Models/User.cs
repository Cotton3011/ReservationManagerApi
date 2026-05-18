namespace ReservationManagerApi.Models;

/// <summary>
/// ユーザー（認証・認可の主体）
/// </summary>
public class User
{
    public Guid Id { get; set; }

    /// <summary>ログイン用メールアドレス（一意）</summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>BCrypt でハッシュ化したパスワード</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>User または Admin</summary>
    public UserRole Role { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    // ナビゲーションプロパティ
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
