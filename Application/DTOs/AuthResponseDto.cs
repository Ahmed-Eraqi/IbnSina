namespace Application.DTOs;

public record AuthResponseDto(string Token, DateTime ExpiresAt, string RefreshToken, UserDto User);
