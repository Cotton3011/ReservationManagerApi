using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Controllers;

/// <summary>
/// 一般ユーザー向け予約 API
/// </summary>
[ApiController]
[Route("reservations")]
[Authorize]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    /// <summary>予約を新規作成</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status201Created)]
    public async Task<ActionResult<ReservationResponse>> Create([FromBody] CreateReservationRequest request)
    {
        var userId = GetCurrentUserId();
        var result = await _reservationService.CreateAsync(userId, request);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>自分の予約一覧を取得</summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ReservationResponse>>> GetMyReservations()
    {
        var userId = GetCurrentUserId();
        var result = await _reservationService.GetMyReservationsAsync(userId);
        return Ok(result);
    }

    /// <summary>予約詳細を取得（自分の予約のみ）</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReservationResponse>> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");
        var result = await _reservationService.GetByIdAsync(id, userId, isAdmin);
        return Ok(result);
    }

    /// <summary>自分の予約をキャンセル</summary>
    [HttpPatch("{id:guid}/cancel")]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReservationResponse>> Cancel(Guid id)
    {
        var userId = GetCurrentUserId();
        var result = await _reservationService.CancelByUserAsync(id, userId);
        return Ok(result);
    }

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(claim!);
    }
}
