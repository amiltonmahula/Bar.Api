public class Customer : EntityBase
{
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; } 
    public string PasswordHash { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public bool IsActive { get; set; }
    public DateTime BirthDate { get; set; }
    public string RefreshToken { get; set; } = string.Empty;

    public DateTime RefreshTokenExpiry { get; set; } 
}