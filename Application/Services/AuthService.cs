using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using System.Text.RegularExpressions;

namespace Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto input)
    {
        string email = input.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(email))
            throw new ArgumentException("An account with this email already exists.");

        User user = new User
        {
            FullName = input.FullName.Trim(),
            Email = email,
            Phone = CleanPhone(input.Phone),
            PasswordHash = _passwordHasher.Hash(input.Password),
            Role = Roles.User
        };

        await _userRepository.AddAsync(user);
        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto input)
    {
        string email = input.Email.Trim().ToLowerInvariant();

        User? user = await _userRepository.GetByEmailAsync(email);
        if (user == null || !_passwordHasher.Verify(input.Password, user.PasswordHash))
            return null;

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> RefreshAsync(string refreshToken)
    {
        string hash = _tokenService.HashToken(refreshToken);

        User? user = await _userRepository.GetByRefreshTokenHashAsync(hash);
        if (user == null
            || user.RefreshTokenExpiresAt == null
            || user.RefreshTokenExpiresAt <= DateTime.UtcNow)
            return null;

        return await CreateAuthResponseAsync(user);
    }

    public async Task LogoutAsync(int userId)
    {
        User? user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return;

        user.RefreshTokenHash = null;
        user.RefreshTokenExpiresAt = null;
        await _userRepository.SaveChangesAsync();
    }

    public async Task<UserDto?> GetProfileAsync(int userId)
    {
        User? user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return null;

        return UserDto.From(user);
    }
    public async Task<UserDto?> UpdateProfileAsync(int userId, UpdateProfileDto input)
    {
        User? user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            return null;

        user.FullName = input.FullName.Trim();
        user.Phone = CleanPhone(input.Phone);
        user.Address = string.IsNullOrWhiteSpace(input.Address) ? null : input.Address.Trim();

        await _userRepository.SaveChangesAsync();
        return UserDto.From(user);
    }

    // Empty becomes null. Spaces and dashes are removed. Must be 8 to 15 digits, with an optional leading +.
    private static string? CleanPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        string cleaned = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());

        if (!Regex.IsMatch(cleaned, @"^\+?[0-9]{8,15}$"))
            throw new ArgumentException("Enter a valid phone number.");

        return cleaned;
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(User user)
    {
        var access = _tokenService.CreateAccessToken(user);
        string refreshToken = _tokenService.CreateRefreshToken();

        user.RefreshTokenHash = _tokenService.HashToken(refreshToken);
        user.RefreshTokenExpiresAt = _tokenService.GetRefreshTokenExpiry();
        await _userRepository.SaveChangesAsync();

        return new AuthResponseDto(access.Token, access.ExpiresAt, refreshToken, UserDto.From(user));
    }
}