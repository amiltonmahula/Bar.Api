public interface INotificationService
{
    Task<NotificationResponse> CreateNotificationAsync(CreateNotificationRequest req, Guid adminId);
    Task<IEnumerable<NotificationResponse>> GetMyNotificationsAsync(Guid customerid);
    Task<bool> MarkAsReadAsync(Guid notificationId, Guid customerId);
}