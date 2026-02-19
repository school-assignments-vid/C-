using UserSystem.Models;

namespace UserSystem.Services;

public class UserService
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public void AddUser(string name, string email, int age, string role)
    {
        User? user = new User(name, email, age, role);
        user.Id = _nextId++;
        _users.Add(user);
    }

    public List<User> GetAllUsers()
    {
        return _users;
    }

    public List<User> GetUsersOverAge(int age)
    {
        return _users.Where(u => u.Age > age).ToList();
    }

    public User? GetUserById(int id)
    {
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public User? FindByEmail(string email)
    {
        return _users.FirstOrDefault(u => u.Email == email);
    }

    public bool UpdateUser(int id, string name, string email, int age)
    {
        User? user = GetUserById(id);
        if (user != null)
        {
            user.Name = name;
            user.Email = email;
            user.Age = age;
            return true;
        }
        return false;
    }
    public bool RemoveUser(int id)
    {
        User? user = GetUserById(id);
        if (user != null)
        {
            _users.Remove(user);
            return true;
        }
        return false;
    }
}