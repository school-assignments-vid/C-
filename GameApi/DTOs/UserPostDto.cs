using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public class UserPostDto
{
    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(2)]
    public string Navn { get; set; } = string.Empty;
}