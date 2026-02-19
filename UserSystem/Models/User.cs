namespace UserSystem.Models;

public class User
{
    #region Properties
    private int _id;
    private string _name;
    private string _email;
    private int _age;

    public int Id
    { get => _id; set => _id = value; }
    public string Name
    { get => _name; set => _name = value; }
    public string Email
    { get => _email; set => _email = value.Contains("@") ? value : _email; }
    public int Age
    { get => _age; set => _age = value < 0 ? 0 : value; }
    public string Role { get; set; }
    #endregion

    #region Constructors
    public User(string name, string email, int age, string role = "Bruger")
    {
        Name = name;
        Email = email;
        Age = age;
        Role = role;
    }
    #endregion

    #region Methods
    public string GetInfo()
    {
        return $"{Name}, {Email}, {Age} år, {Role}";
    }

    public bool IsValidEmail()
    {
        if (Email.Contains("@"))
        {
            return true;
        }
        return false;
    }
    #endregion
}