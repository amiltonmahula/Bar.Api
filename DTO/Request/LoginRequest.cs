using System.ComponentModel.DataAnnotations;
public record LoginRequest
{
    [Required(ErrorMessage = "Telefone ou Email obrigatório")]
    public string PhoneOrEmail { get; init; } = null!; 

    [Required]
    public string Password { get; init; } = null!;
}
