using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Controllers;

/// <summary>
/// 管理者向け予約 API
/// </summary>
[ApiController]
[Route("admin/reservations")]
[Authorize(Roles = "Admin")]
public class AdminReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public AdminReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    /// <summary>全予約を一覧取得</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReservationResponse>>> GetAll()
    {
        var result = await _reservationService.GetAllForAdminAsync();
        return Ok(result);
    }

    /// <summary>予約を承認（Pending → Confirmed）</summary>
    [HttpPatch("{id:guid}/confirm")]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReservationResponse>> Confirm(Guid id)
    {
        var result = await _reservationService.ConfirmAsync(id);
        return Ok(result);
    }

    /// <summary>予約をキャンセル（管理者）</summary>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReservationResponse>> Cancel(Guid id)
    {
        var result = await _reservationService.CancelByAdminAsync(id);
        return Ok(result);
    }
}
