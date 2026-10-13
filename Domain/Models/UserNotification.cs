public class UserNotification
{
    public Guid Id { get; set; }
    public Guid NotificationId { get; set; }
    public Notification Notification { get; set; }
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    
}