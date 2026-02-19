using GameApi.Models;

namespace GameApi.Repositories;

public class UserRepository : IUserRepository
{
    private static readonly List<User> _users = new List<User>
    {
        new User
        {
            Id = "1",
            Email = "user@example.com",
            Navn = "Test Bruger",
            Oprettet = DateTime.UtcNow.AddDays(-10),
            Opdateret = DateTime.UtcNow
        }
    };

    public Task<List<User>> GetAllAsync()
    {
        return Task.FromResult(_users);
    }

    public Task<User?> GetByIdAsync(string id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        return Task.FromResult(user);
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        var user = _users.FirstOrDefault(u => u.Email == email);
        return Task.FromResult(user);
    }

    public Task<User> AddAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(User user)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(string id)
    {
        throw new NotImplementedException();
    }
}