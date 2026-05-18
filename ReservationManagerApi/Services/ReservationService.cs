using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReservationManagerApi.Common;
using ReservationManagerApi.Common.Exceptions;
using ReservationManagerApi.Data;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Models;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Services;

/// <summary>
/// 予約の作成・取得・キャンセル・承認
/// 重複判定・営業時間チェックなどの業務ロジックをここに集約
/// </summary>
public class ReservationService : IReservationService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public ReservationService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ReservationResponse> CreateAsync(Guid userId, CreateReservationRequest request)
    {
        // リクエストの時刻を UTC に正規化
        var startTime = NormalizeToUtc(request.StartTime);
        var endTime = NormalizeToUtc(request.EndTime);

        // 業務ルールの検証
        ValidateReservationTimes(startTime, endTime);

        var resource = await _context.Resources.FindAsync(request.ResourceId);
        if (resource == null)
        {
            throw new NotFoundException("指定されたリソースが見つかりません。");
        }

        if (!resource.IsActive)
        {
            throw new BadRequestException("このリソースは現在予約を受け付けていません。");
        }

        // 重複予約チェック
        var hasOverlap = await HasOverlappingReservationAsync(request.ResourceId, startTime, endTime);
        if (hasOverlap)
        {
            throw new ConflictException("指定された時間帯は既に予約されています。");
        }

        var reservation = new Reservation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ResourceId = request.ResourceId,
            StartTime = startTime,
            EndTime = endTime,
            Status = ReservationStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        return await GetReservationResponseAsync(reservation.Id);
    }

    public async Task<IReadOnlyList<ReservationResponse>> GetMyReservationsAsync(Guid userId)
    {
        var reservations = await _context.Reservations
            .Include(r => r.Resource)
            .Include(r => r.User)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return _mapper.Map<IReadOnlyList<ReservationResponse>>(reservations);
    }

    public async Task<ReservationResponse> GetByIdAsync(Guid reservationId, Guid userId, bool isAdmin)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Resource)
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
        {
            throw new NotFoundException("予約が見つかりません。");
        }

        // 一般ユーザーは自分の予約のみ閲覧可能
        if (!isAdmin && reservation.UserId != userId)
        {
            throw new ForbiddenException("この予約を閲覧する権限がありません。");
        }

        return _mapper.Map<ReservationResponse>(reservation);
    }

    public async Task<ReservationResponse> CancelByUserAsync(Guid reservationId, Guid userId)
    {
        var reservation = await GetReservationOrThrowAsync(reservationId);

        if (reservation.UserId != userId)
        {
            throw new ForbiddenException("自分の予約のみキャンセルできます。");
        }

        if (reservation.Status == ReservationStatus.Canceled)
        {
            throw new BadRequestException("この予約は既にキャンセル済みです。");
        }

        reservation.Status = ReservationStatus.Canceled;
        reservation.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetReservationResponseAsync(reservation.Id);
    }

    public async Task<IReadOnlyList<ReservationResponse>> GetAllForAdminAsync()
    {
        var reservations = await _context.Reservations
            .Include(r => r.Resource)
            .Include(r => r.User)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return _mapper.Map<IReadOnlyList<ReservationResponse>>(reservations);
    }

    public async Task<ReservationResponse> ConfirmAsync(Guid reservationId)
    {
        var reservation = await GetReservationOrThrowAsync(reservationId);

        if (reservation.Status == ReservationStatus.Canceled)
        {
            throw new BadRequestException("キャンセル済みの予約は承認できません。");
        }

        if (reservation.Status == ReservationStatus.Confirmed)
        {
            throw new BadRequestException("この予約は既に承認済みです。");
        }

        reservation.Status = ReservationStatus.Confirmed;
        reservation.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetReservationResponseAsync(reservation.Id);
    }

    public async Task<ReservationResponse> CancelByAdminAsync(Guid reservationId)
    {
        var reservation = await GetReservationOrThrowAsync(reservationId);

        if (reservation.Status == ReservationStatus.Canceled)
        {
            throw new BadRequestException("この予約は既にキャンセル済みです。");
        }

        reservation.Status = ReservationStatus.Canceled;
        reservation.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await GetReservationResponseAsync(reservation.Id);
    }

    /// <summary>
    /// 予約時刻の業務ルール検証
    /// </summary>
    private static void ValidateReservationTimes(DateTime startTime, DateTime endTime)
    {
        var now = DateTime.UtcNow;

        // 開始 >= 終了 は禁止
        if (startTime >= endTime)
        {
            throw new BadRequestException("開始時刻は終了時刻より前である必要があります。");
        }

        // 過去日時の予約は禁止
        if (startTime < now)
        {
            throw new BadRequestException("過去の日時では予約できません。");
        }

        // 営業時間チェック（09:00 〜 18:00、UTC の時刻部分で判定）
        ValidateBusinessHours(startTime);
        ValidateBusinessHours(endTime);

        // 30分単位の推奨（開始・終了が30分刻み、所要時間も30分の倍数）
        ValidateThirtyMinuteSlots(startTime, endTime);
    }

    /// <summary>営業時間内かどうか（終了時刻は 18:00 ちょうどまで OK）</summary>
    private static void ValidateBusinessHours(DateTime dateTime)
    {
        var time = dateTime.TimeOfDay;
        var open = TimeSpan.FromHours(BusinessConstants.BusinessHoursStartHour);
        var close = TimeSpan.FromHours(BusinessConstants.BusinessHoursEndHour);

        if (time < open || time > close)
        {
            throw new BadRequestException(
                $"予約可能時間は {BusinessConstants.BusinessHoursStartHour:00}:00 〜 {BusinessConstants.BusinessHoursEndHour:00}:00（UTC）です。");
        }
    }

    /// <summary>30分単位の枠であることを検証</summary>
    private static void ValidateThirtyMinuteSlots(DateTime startTime, DateTime endTime)
    {
        if (startTime.Minute % BusinessConstants.ReservationSlotMinutes != 0 ||
            startTime.Second != 0 || startTime.Millisecond != 0)
        {
            throw new BadRequestException("開始時刻は30分単位（例: 09:00, 09:30）で指定してください。");
        }

        if (endTime.Minute % BusinessConstants.ReservationSlotMinutes != 0 ||
            endTime.Second != 0 || endTime.Millisecond != 0)
        {
            throw new BadRequestException("終了時刻は30分単位（例: 10:00, 10:30）で指定してください。");
        }

        var durationMinutes = (endTime - startTime).TotalMinutes;
        if (durationMinutes % BusinessConstants.ReservationSlotMinutes != 0)
        {
            throw new BadRequestException("予約時間は30分単位で指定してください。");
        }
    }

    /// <summary>
    /// 重複判定:
    /// 既存.StartTime &lt; 新規.EndTime かつ 新規.StartTime &lt; 既存.EndTime
    /// Canceled の予約は除外
    /// </summary>
    private async Task<bool> HasOverlappingReservationAsync(
        Guid resourceId,
        DateTime startTime,
        DateTime endTime)
    {
        return await _context.Reservations.AnyAsync(r =>
            r.ResourceId == resourceId &&
            r.Status != ReservationStatus.Canceled &&
            r.StartTime < endTime &&
            startTime < r.EndTime);
    }

    private static DateTime NormalizeToUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,
            DateTimeKind.Local => dateTime.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
        };
    }

    private async Task<Reservation> GetReservationOrThrowAsync(Guid reservationId)
    {
        var reservation = await _context.Reservations.FindAsync(reservationId);
        if (reservation == null)
        {
            throw new NotFoundException("予約が見つかりません。");
        }

        return reservation;
    }

    private async Task<ReservationResponse> GetReservationResponseAsync(Guid reservationId)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Resource)
            .Include(r => r.User)
            .FirstAsync(r => r.Id == reservationId);

        return _mapper.Map<ReservationResponse>(reservation);
    }
}
