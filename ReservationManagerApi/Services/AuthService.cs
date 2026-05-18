using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ReservationManagerApi.Common.Exceptions;
using ReservationManagerApi.Data;
using ReservationManagerApi.Dtos.Requests;
using ReservationManagerApi.Dtos.Responses;
using ReservationManagerApi.Models;
using ReservationManagerApi.Services.Interfaces;

namespace ReservationManagerApi.Services;

/// <summary>
/// ユーザー登録・ログイン・自分の情報取得
/// </summary>
public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;

    public AuthService(
        ApplicationDbContext context,
        ITokenService tokenService,
        IMapper mapper)
    {
        _context = context;
        _tokenService = tokenService;
        _mapper = mapper;
    }

    public async Task<UserResponse> RegisterAsync(RegisterRequest request)
    {
        // メールアドレスの重複チェック
        var exists = await _context.Users.AnyAsync(u => u.Email == request.Email);
        if (exists)
        {
            throw new ConflictException("このメールアドレスは既に登録されています。");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return _mapper.Map<UserResponse>(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant());

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAppException("メールアドレスまたはパスワードが正しくありません。");
        }

        var token = _tokenService.GenerateToken(user, out var expiresAt);

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = expiresAt
        };
    }

    public async Task<UserResponse> GetCurrentUserAsync(Guid userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            throw new NotFoundException("ユーザーが見つかりません。");
        }

        return _mapper.Map<UserResponse>(user);
    }
}
