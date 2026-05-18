namespace ReservationManagerApi.Common.Exceptions;

/// <summary>重複予約など競合が発生した場合（409）</summary>
public class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status409Conflict;
}
