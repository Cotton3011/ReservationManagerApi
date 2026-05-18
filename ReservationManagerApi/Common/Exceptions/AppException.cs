namespace ReservationManagerApi.Common.Exceptions;

/// <summary>
/// API 全体で扱う業務例外の基底クラス
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message)
    {
    }

    /// <summary>HTTP ステータスコード</summary>
    public abstract int StatusCode { get; }
}
