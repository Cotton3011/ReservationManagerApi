namespace ReservationManagerApi.Dtos.Requests;

/// <summary>予約作成リクエスト</summary>
public class CreateReservationRequest
{
    public Guid ResourceId { get; set; }

    /// <summary>開始時刻（UTC 推奨）</summary>
    public DateTime StartTime { get; set; }

    /// <summary>終了時刻（UTC 推奨）</summary>
    public DateTime EndTime { get; set; }
}
