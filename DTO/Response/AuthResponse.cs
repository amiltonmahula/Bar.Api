public record AuthResponse
{
    public string AccessToken { get; init; } = null!;
    public string RefreshToken { get; init; } = null!;
    public Guid CustomerId { get; init; }
    public string Role { get; init; } = null!;
    public DateTime AccessTokenExpiresAt { get; init; }

    public AuthResponse(string access, string refresh, Guid id, string role = "Customer")
    {
        AccessToken = access;
        RefreshToken = refresh;
        CustomerId = id;
        Role = role;
        AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);
    }
}