namespace ReservationManagerApi.Dtos.Responses;

/// <summary>予約情報レスポンス</summary>
public class ReservationResponse
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string? UserEmail { get; set; }

    public Guid ResourceId { get; set; }

    public string? ResourceName { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
