using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReservationManagerApi.Common.Exceptions;
using ReservationManagerApi.Data;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Mappings;
using ReservationManagerApi.Services;
using Moq;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Tests.Services;

/// <summary>認証サービスの基本テスト</summary>
public class AuthServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        var mapper = mapperConfig.CreateMapper();

        var tokenServiceMock = new Mock<ITokenService>();
        tokenServiceMock
            .Setup(t => t.GenerateToken(It.IsAny<ReservationManagerApi.Models.User>(), out It.Ref<DateTime>.IsAny))
            .Returns("test-token");

        _authService = new AuthService(_context, tokenServiceMock.Object, mapper);
    }

    [Fact]
    public async Task RegisterAsync_NewUser_ReturnsUserResponse()
    {
        var result = await _authService.RegisterAsync(new RegisterRequest
        {
            Email = "newuser@example.com",
            Password = "Password123"
        });

        Assert.Equal("newuser@example.com", result.Email);
        Assert.Equal("User", result.Role);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ThrowsConflict()
    {
        await _authService.RegisterAsync(new RegisterRequest
        {
            Email = "dup@example.com",
            Password = "Password123"
        });

        var act = () => _authService.RegisterAsync(new RegisterRequest
        {
            Email = "dup@example.com",
            Password = "Password123"
        });

        await Assert.ThrowsAsync<ConflictException>(act);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorized()
    {
        await _authService.RegisterAsync(new RegisterRequest
        {
            Email = "login@example.com",
            Password = "Password123"
        });

        var act = () => _authService.LoginAsync(new LoginRequest
        {
            Email = "login@example.com",
            Password = "WrongPassword"
        });

        await Assert.ThrowsAsync<UnauthorizedAppException>(act);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
