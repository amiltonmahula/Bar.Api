using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _context;
    private readonly IHubContext<NotificationHub> _hubContext;
    
    public NotificationService(AppDbContext context, 
    IHubContext<NotificationHub> hubContext, 
    IUnitOfWork unitOfWork)
    {
        _context = context;
        _hubContext = hubContext;
        _unitOfWork = unitOfWork;
    }
    public async Task<NotificationResponse> CreateNotificationAsync(
    CreateNotificationRequest req, 
    Guid adminId)
    {
        var notif = new Notification(req.Title, req.Message, req.Type, adminId, req.ImageUrl, req.ProductId, req.EventDate); 

        _context.Notifications.Add(notif);

        // cria UserNotification para todos os clientes ativos
        var clientesIds = await _context.Customers.Where(c => c.IsActive && c.Role == ERole.Cliente).Select(c => c.Id).ToListAsync();
        var userNotifs = clientesIds.Select(id => new UserNotification {
            Id = Guid.NewGuid(), NotificationId = notif.Id, CustomerId = id
        });
        
        _context.UserNotifications.AddRange(userNotifs);

        await _unitOfWork.CompleteAsync();
        
        await _hubContext.Clients.Group("bar-clients")
            .SendAsync("NewNotificaion", new
            {
                notif.Id,
                notif.Title,
                notif.Message,
                notif.Type,
                notif.ImageUrl,
                notif.CreatedAt
            });

        return new NotificationResponse(
            notif.Id,
            notif.Title,
            notif.Message,
            notif.Type.ToString(),
            notif.ImageUrl,
            notif.CreatedAt,
            notif.EventDate,
            false
        );
    }

    public async Task<IEnumerable<NotificationResponse>> GetMyNotificationsAsync(Guid customerid)
    {
        return await _context.UserNotifications
        .Where(un => un.CustomerId == customerid)
        .Include(un => un.Notification)
        .OrderByDescending(un => un.Notification.CreatedAt)
        .Select(un => new NotificationResponse(
            un.Notification.Id,
            un.Notification.Title,
            un.Notification.Message,
            un.Notification.Type.ToString(),
            un.Notification.ImageUrl,
            un.Notification.CreatedAt,
            un.ReadAt,
            true
        ))
        .Take(15)
        .ToListAsync();
    }


    public async Task<bool> MarkAsReadAsync(Guid notificationId, Guid customerId)
    {
        var userNotif = await _context.UserNotifications
        .FirstOrDefaultAsync(un => un.NotificationId == notificationId && un.CustomerId == customerId);

        if( userNotif == null) return false;

        userNotif.IsRead = true;
        userNotif.ReadAt = DateTime.UtcNow;
        await _unitOfWork.CompleteAsync();

        return true;
    }
}