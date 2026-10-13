using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

public class NotificationHub : Hub
{
    [Authorize(Roles = "Cliente")]
    public async Task JoinBarGroup()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, "bar-clients");    
    }
}