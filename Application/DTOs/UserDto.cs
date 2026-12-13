using Domain.Entities;

namespace Application.DTOs;

public record UserDto(int Id, string FullName, string Email, string Role, DateTime CreatedAt, string? Phone, string? Address)
{
    public static UserDto From(User user)
    {
        return new UserDto(user.Id, user.FullName, user.Email, user.Role, user.CreatedAt, user.Phone, user.Address);
    }
}
