public record CreateNotificationRequest(
    string Title,
    string Message,
    ENotificationType Type,
    string? ImageUrl,
    Guid? ProductId,
    DateTime? EventDate
    //bool SendPush
);
