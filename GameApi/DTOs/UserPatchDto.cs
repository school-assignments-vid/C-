using System.ComponentModel.DataAnnotations;

namespace GameApi.DTOs;

public class UserPatchDto
{
    [EmailAddress]
    public string? Email { get; set; }

    [MinLength(2)]
    public string? Navn { get; set; }
}