using System.ComponentModel.DataAnnotations;

public record ProductRequest
{
    [Required]
    public string Name { get; set; }

    [Required]
    public decimal Price { get; set; }

    public string? Photo { get; set; }

}