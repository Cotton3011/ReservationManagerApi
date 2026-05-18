namespace ReservationManagerApi.Dtos.Responses;

/// <summary>例外 Middleware が返すエラーレスポンス</summary>
public class ApiErrorResponse
{
    public int StatusCode { get; set; }

    public string Message { get; set; } = string.Empty;

    public string? TraceId { get; set; }
}
