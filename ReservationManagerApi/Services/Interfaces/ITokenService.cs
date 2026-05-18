using ReservationManagerApi.Models;

namespace ReservationManagerApi.Services.Interfaces;

/// <summary>JWT トークン生成</summary>
public interface ITokenService
{
    string GenerateToken(User user, out DateTime expiresAt);
}
