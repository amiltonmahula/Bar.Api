using System.ComponentModel.DataAnnotations;
public record RegisterRequest
{
    [Required(ErrorMessage = "Nome obrigatório")]
    [MinLength(3, ErrorMessage = "Nome muito curto")]
    public string FullName { get; init; } = null!;

    [Required]
    [Phone]
    [RegularExpression(@"^\+2449\d{8}$", ErrorMessage = "Telefone deve ser +2449XXXXXXXX")]
    public string PhoneNumber { get; init; } = null!;

    [EmailAddress(ErrorMessage = "Email inválido")]
    public string? Email { get; init; }

    [Required]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    public string Password { get; init; } = null!;

    [Required]
    [Compare("Password", ErrorMessage = "Senhas não coincidem")]
    public string ConfirmPassword { get; init; } = null!;

    [Required]
    public DateTime BirthDate { get; init;}
    
    //public bool AcceptTerms { get; init; } = false;
}
