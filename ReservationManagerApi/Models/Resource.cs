namespace ReservationManagerApi.Models;

/// <summary>
/// 予約対象リソース（会議室・診察室・トレーナー枠など）
/// </summary>
public class Resource
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    /// <summary>無効化されたリソースは新規予約不可</summary>
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
