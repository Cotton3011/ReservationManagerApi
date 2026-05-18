using System.Net;
using System.Text.Json;
using ReservationManagerApi.Common.Exceptions;
using ReservationManagerApi.Dtos.Responses;

namespace ReservationManagerApi.Middleware;

/// <summary>
/// 未処理例外を JSON 形式の統一レスポンスに変換する Middleware
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (AppException ex)
        {
            // 業務例外はそのままステータスコードを返す
            await WriteErrorResponseAsync(context, ex.StatusCode, ex.Message);
        }
        catch (Exception ex)
        {
            // 想定外の例外は 500 としてログに残す
            _logger.LogError(ex, "Unhandled exception occurred.");
            await WriteErrorResponseAsync(context, (int)HttpStatusCode.InternalServerError, "サーバー内部でエラーが発生しました。");
        }
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var response = new ApiErrorResponse
        {
            StatusCode = statusCode,
            Message = message,
            TraceId = context.TraceIdentifier
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
