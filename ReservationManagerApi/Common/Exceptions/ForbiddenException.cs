namespace ReservationManagerApi.Common.Exceptions;

/// <summary>権限不足の場合（403）</summary>
public class ForbiddenException : AppException
{
    public ForbiddenException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status403Forbidden;
}
