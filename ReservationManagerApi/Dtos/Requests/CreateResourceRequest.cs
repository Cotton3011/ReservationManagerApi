namespace ReservationManagerApi.Dtos.Requests;

/// <summary>リソース作成リクエスト（Admin）</summary>
public class CreateResourceRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
