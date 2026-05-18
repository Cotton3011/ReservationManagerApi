namespace ReservationManagerApi.Models;

/// <summary>
/// 予約の状態
/// </summary>
public enum ReservationStatus
{
    /// <summary>申請中（管理者の承認待ち）</summary>
    Pending = 0,

    /// <summary>確定済み</summary>
    Confirmed = 1,

    /// <summary>キャンセル済み（重複判定の対象外）</summary>
    Canceled = 2
}
