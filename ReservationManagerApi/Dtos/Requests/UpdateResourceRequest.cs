namespace ReservationManagerApi.Dtos.Requests;

/// <summary>リソース更新リクエスト（Admin）</summary>
public class UpdateResourceRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}
