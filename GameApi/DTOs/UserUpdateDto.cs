using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public class UserUpdateDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(2)]
    public string Navn { get; set; } = string.Empty;
}