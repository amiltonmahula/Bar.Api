public class Customer : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; } 
    public string PasswordHash { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public bool IsActive { get; set; }
    public string RefreshToken { get; set; } = string.Empty;

    public ERole Role { get; set; }

    public DateTime RefreshTokenExpiry { get; set; } 
}