using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;

namespace ReservationManagerApi.Services.Interfaces;

/// <summary>認証関連のサービス</summary>
public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request);

    Task<AuthResponse> LoginAsync(LoginRequest request);

    Task<UserResponse> GetCurrentUserAsync(Guid userId);
}
