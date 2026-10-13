public record NotificationResponse(
    Guid Id, 
    string Title, 
    string Message, 
    string Type, 
    string? ImageUrl,
    DateTime CreatedAt, 
    DateTime? EventDate, 
    bool IsRead
);
