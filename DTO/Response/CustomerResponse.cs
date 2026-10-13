public record CustomerResponse
{
    public string FullName { get; set; }
    public Guid Id { get; set; }
    public string Email { get; set; }
    public bool IsActive { get; set; }
    public ERole Role { get; set; }
    public ESexo Sexo { get; set; }

}