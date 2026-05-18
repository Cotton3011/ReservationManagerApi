namespace ReservationManagerApi.Common.Exceptions;

/// <summary>リクエスト内容が不正な場合（400）</summary>
public class BadRequestException : AppException
{
    public BadRequestException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status400BadRequest;
}
