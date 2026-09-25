using System.ComponentModel.DataAnnotations;
public record LoginRequest
{
    [Required(ErrorMessage = "Email obrigatório")]
    public string Email { get; init; } = null!; 

    [Required]
    public string Password { get; init; } = null!;
}
