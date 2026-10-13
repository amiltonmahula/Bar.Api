public record ProductResponse(
    Guid Id, 
    string Name, 
    decimal Price, 
    DateTime CreatedAt,
    string? Photo
);