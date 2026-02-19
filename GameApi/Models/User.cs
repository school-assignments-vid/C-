namespace GameApi.Models;

public class User
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Navn { get; set; } = string.Empty;
    public DateTime Oprettet { get; set; } = DateTime.UtcNow;
    public DateTime Opdateret { get; set; } = DateTime.UtcNow;
}