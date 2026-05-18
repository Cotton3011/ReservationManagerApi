namespace ReservationManagerApi.Common.Exceptions;

/// <summary>リソースが見つからない場合（404）</summary>
public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status404NotFound;
}
