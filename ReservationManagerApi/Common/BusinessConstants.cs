namespace ReservationManagerApi.Common;

/// <summary>
/// 予約ビジネスルールで使う定数
/// </summary>
public static class BusinessConstants
{
    /// <summary>営業開始時刻（時）※ UTC の時刻部分で判定</summary>
    public const int BusinessHoursStartHour = 9;

    /// <summary>営業終了時刻（時）※ 18:00 まで利用可能</summary>
    public const int BusinessHoursEndHour = 18;

    /// <summary>予約枠の推奨単位（分）</summary>
    public const int ReservationSlotMinutes = 30;

    /// <summary>JWT 設定セクション名</summary>
    public const string JwtSectionName = "Jwt";
}
