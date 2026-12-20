using FaultTracking.Business.Exceptions;
using FaultTracking.Business.Interfaces;
using FaultTracking.Business.Security;
using FaultTracking.Common.Dtos;
using FaultTracking.Common.Entities;
using FaultTracking.Common.Enums;
using FaultTracking.DataAccess.Interfaces;

namespace FaultTracking.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.GetByEmailAsync(email) is not null)
        {
            throw new BusinessException("Bu e-posta adresi zaten kayitli.");
        }

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            Role = UserRole.Citizen,
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user);
        return _tokenService.CreateToken(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(email);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("E-posta veya sifre hatali.");
        }

        return _tokenService.CreateToken(user);
    }
}
