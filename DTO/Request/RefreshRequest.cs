using System.ComponentModel.DataAnnotations;
public record RefreshRequest
{
    [Required]
    public string RefreshToken { get; init; } = null!;
}