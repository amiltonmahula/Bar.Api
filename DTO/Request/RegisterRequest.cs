using System.ComponentModel.DataAnnotations;
public record RegisterRequest
{
    [Required(ErrorMessage = "Nome obrigatório")]
    [MinLength(3, ErrorMessage = "Nome muito curto")]
    public string FullName { get; init; } = null!;
    [Required]
    [EmailAddress(ErrorMessage = "Email inválido")]
    public string? Email { get; init; }

    [Required]
    [MinLength(6, ErrorMessage = "Mínimo 6 caracteres")]
    public string Password { get; init; } = null!;

    [Required]
    [Compare("Password", ErrorMessage = "Senhas não coincidem")]
    public string ConfirmPassword { get; init; } = null!;

    [Required(ErrorMessage = "Informe o sexo")]
    public ESexo Sexo { get; init; }
    
    //public bool AcceptTerms { get; init; } = false;
}
