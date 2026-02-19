using UserSystem.Services;

var service = new UserService();

service.AddUser("arne", "arne@example.com", 67, "Bruger");
service.AddUser("bodil", "bodil@example.com", 48, "Bruger");
service.AddUser("carsten", "carsten@example.com", 22, "Admin");

Console.WriteLine("Brugere:");
foreach (var user in service.GetAllUsers())
{
    Console.WriteLine($"    {user.Id}: {user.Name}");
}

Console.WriteLine("\nBrugere over 30 år:");
var usersOver30 = service.GetUsersOverAge(30);
foreach (var user in usersOver30)
{
    Console.WriteLine($"    {user.Id}: {user.GetInfo()}");
}
Console.WriteLine($"Antal brugere over 30 år: {usersOver30.Count()}");