using Microsoft.EntityFrameworkCore;
using ReservationManagerApi.Common.Exceptions;
using ReservationManagerApi.Data;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Models;
using ReservationManagerApi.Services;
using AutoMapper;
using ReservationManagerApi.Mappings;

namespace ReservationManagerApi.Tests.Services;

/// <summary>
/// 予約の重複判定・営業時間・過去日時などの基本テスト
/// </summary>
public class ReservationValidationTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ReservationService _service;
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _resourceId = Guid.NewGuid();

    public ReservationValidationTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        var mapper = mapperConfig.CreateMapper();
        _service = new ReservationService(_context, mapper);

        SeedData();
    }

    private void SeedData()
    {
        _context.Users.Add(new User
        {
            Id = _userId,
            Email = "test@example.com",
            PasswordHash = "hash",
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        _context.Resources.Add(new Resource
        {
            Id = _resourceId,
            Name = "テスト会議室",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        _context.SaveChanges();
    }

    /// <summary>未来の30分枠で予約が作成できること</summary>
    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesReservation()
    {
        var tomorrow = DateTime.UtcNow.Date.AddDays(1).AddHours(10);

        var request = new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = tomorrow,
            EndTime = tomorrow.AddMinutes(30)
        };

        var result = await _service.CreateAsync(_userId, request);

        Assert.Equal(ReservationStatus.Pending.ToString(), result.Status);
        Assert.Equal(_resourceId, result.ResourceId);
    }

    /// <summary>重複する時間帯の予約は ConflictException になること</summary>
    [Fact]
    public async Task CreateAsync_OverlappingReservation_ThrowsConflict()
    {
        var start = GetNextBusinessSlot(10);
        var end = start.AddMinutes(30);

        await _service.CreateAsync(_userId, new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = start,
            EndTime = start.AddHours(1)
        });

        // 10:00-11:00 のあと 10:30-11:30 は30分刻みかつ時間帯が重複
        var act = () => _service.CreateAsync(_userId, new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = start.AddMinutes(30),
            EndTime = end.AddMinutes(30)
        });

        await Assert.ThrowsAsync<ConflictException>(act);
    }

    /// <summary>Canceled の予約は重複判定から除外されること</summary>
    [Fact]
    public async Task CreateAsync_CanceledReservation_DoesNotBlockNewReservation()
    {
        var start = GetNextBusinessSlot(11);
        var end = start.AddMinutes(30);

        var first = await _service.CreateAsync(_userId, new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = start,
            EndTime = end
        });

        await _service.CancelByUserAsync(first.Id, _userId);

        var second = await _service.CreateAsync(_userId, new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = start,
            EndTime = end
        });

        Assert.NotEqual(first.Id, second.Id);
    }

    /// <summary>過去日時の予約は BadRequestException になること</summary>
    [Fact]
    public async Task CreateAsync_PastTime_ThrowsBadRequest()
    {
        var act = () => _service.CreateAsync(_userId, new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = DateTime.UtcNow.AddHours(-2),
            EndTime = DateTime.UtcNow.AddHours(-1)
        });

        await Assert.ThrowsAsync<BadRequestException>(act);
    }

    /// <summary>営業時間外は BadRequestException になること</summary>
    [Fact]
    public async Task CreateAsync_OutsideBusinessHours_ThrowsBadRequest()
    {
        var tomorrow = DateTime.UtcNow.Date.AddDays(1).AddHours(20);

        var act = () => _service.CreateAsync(_userId, new CreateReservationRequest
        {
            ResourceId = _resourceId,
            StartTime = tomorrow,
            EndTime = tomorrow.AddMinutes(30)
        });

        await Assert.ThrowsAsync<BadRequestException>(act);
    }

    private static DateTime GetNextBusinessSlot(int hour)
    {
        var date = DateTime.UtcNow.Date.AddDays(1).AddHours(hour);
        if (date <= DateTime.UtcNow)
        {
            date = date.AddDays(1);
        }

        return date;
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
