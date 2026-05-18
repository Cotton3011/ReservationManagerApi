using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;

namespace ReservationManagerApi.Services.Interfaces;

/// <summary>予約管理サービス</summary>
public interface IReservationService
{
    Task<ReservationResponse> CreateAsync(Guid userId, CreateReservationRequest request);

    Task<IReadOnlyList<ReservationResponse>> GetMyReservationsAsync(Guid userId);

    Task<ReservationResponse> GetByIdAsync(Guid reservationId, Guid userId, bool isAdmin);

    Task<ReservationResponse> CancelByUserAsync(Guid reservationId, Guid userId);

    Task<IReadOnlyList<ReservationResponse>> GetAllForAdminAsync();

    Task<ReservationResponse> ConfirmAsync(Guid reservationId);

    Task<ReservationResponse> CancelByAdminAsync(Guid reservationId);
}
