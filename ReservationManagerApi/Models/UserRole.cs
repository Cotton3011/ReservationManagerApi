namespace ReservationManagerApi.Models;

/// <summary>
/// ユーザーの権限ロール
/// </summary>
public enum UserRole
{
    /// <summary>一般ユーザー（自分の予約のみ操作可能）</summary>
    User = 0,

    /// <summary>管理者（リソース管理・全予約の承認・キャンセルが可能）</summary>
    Admin = 1
}
