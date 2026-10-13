public class Customer : EntityBase
{
        
    public string FullName { get; set; }
    public string Email { get; set; }
    public ESexo Sexo { get; set; } 
    public string PasswordHash { get; set; } 
    public string? Photo { get; set; }
    public bool IsActive { get; set; }
    public string? RefreshToken { get; set; }

    public ERole Role { get; set; }

    public DateTime? RefreshTokenExpiry { get; set; } 
}