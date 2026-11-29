using Application.DTOs;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;

namespace Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        List<User> users = await _userRepository.GetAllAsync();
        return users.Select(UserDto.From).ToList();
    }

    public async Task<UserDto?> UpdateRoleAsync(int currentUserId, int targetUserId, string role)
    {
        if (!Roles.IsValid(role))
            throw new ArgumentException("Role must be User or Admin.");

        if (currentUserId == targetUserId)
            throw new ArgumentException("You cannot change your own role.");

        User? user = await _userRepository.GetByIdAsync(targetUserId);
        if (user == null)
            return null;

        user.Role = role;
        await _userRepository.SaveChangesAsync();
        return UserDto.From(user);
    }
}
