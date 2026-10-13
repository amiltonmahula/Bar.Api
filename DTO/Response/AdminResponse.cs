public record AdminResponse
{
    public string AccessToken { get; init; } = null!;
    public string RefreshToken { get; init; } = null!;
    public Guid CustomerId { get; init; }
    public string Role { get; init; } = null!;
    public DateTime AccessTokenExpiresAt { get; init; }

    public AdminResponse(string access, string refresh, Guid id)
    {
        AccessToken = access;
        RefreshToken = refresh;
        CustomerId = id;
        Role = ERole.Admin.ToString();
        AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(15);
    }
}