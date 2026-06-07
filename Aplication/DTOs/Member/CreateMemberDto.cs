using System.ComponentModel.DataAnnotations;

namespace Aplication.DTOs.Member;

public class CreateMemberDto
{
    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}