namespace ReservationManagerApi.Models;

/// <summary>
/// 予約エンティティ（UTC で時刻を保存）
/// </summary>
public class Reservation
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid ResourceId { get; set; }

    /// <summary>予約開始時刻（UTC）</summary>
    public DateTime StartTime { get; set; }

    /// <summary>予約終了時刻（UTC）</summary>
    public DateTime EndTime { get; set; }

    public ReservationStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;

    public Resource Resource { get; set; } = null!;
}
