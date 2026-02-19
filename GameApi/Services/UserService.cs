using GameApi.DTOs;
using GameApi.Models;
using GameApi.Repositories;

namespace GameApi.Services;

public class UserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserGetDto>> GetAllUsersAsync()
    {
        var users = await _userRepository.GetAllAsync();
        return users.Select(MapToGetDto).ToList();
    }

    public async Task<UserGetDto?> GetUserByIdAsync(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        return user != null ? MapToGetDto(user) : null;
    }

    public async Task<UserGetDto?> GetUserByEmailAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        return user != null ? MapToGetDto(user) : null;
    }

    public async Task<UserGetDto> CreateUserAsync(UserPostDto postDto)
    {
        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Email = postDto.Email,
            Navn = postDto.Navn,
            Oprettet = DateTime.UtcNow,
            Opdateret = DateTime.UtcNow
        };

        var createdUser = await _userRepository.AddAsync(user);
        return MapToGetDto(createdUser);
    }

    public async Task<UserGetDto?> UpdateUserAsync(string id, UserUpdateDto updateDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        user.Email = updateDto.Email;
        user.Navn = updateDto.Navn;
        user.Opdateret = DateTime.UtcNow;

        var updated = await _userRepository.UpdateAsync(user);
        return updated ? MapToGetDto(user) : null;
    }

    public async Task<UserGetDto?> PatchUserAsync(string id, UserPatchDto patchDto)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) return null;

        if (patchDto.Email != null)
            user.Email = patchDto.Email;
        if (patchDto.Navn != null)
            user.Navn = patchDto.Navn;

        user.Opdateret = DateTime.UtcNow;

        var updated = await _userRepository.UpdateAsync(user);
        return updated ? MapToGetDto(user) : null;
    }

    public async Task<bool> DeleteUserAsync(string id, UserDeleteDto? deleteDto = null)
    {
        return await _userRepository.DeleteAsync(id);
    }

    private static UserGetDto MapToGetDto(User user)
    {
        return new UserGetDto
        {
            Id = user.Id,
            Email = user.Email,
            Navn = user.Navn,
            Oprettet = user.Oprettet,
            Opdateret = user.Opdateret
        };
    }
}