using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bar.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public class NotificationController : ControllerBase
{
    private readonly NotificationService _notificationService;
    public NotificationController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    [HttpGet("MinhasNotificacoes")]
    [Authorize(Roles = "Customers")]
    public async Task<IActionResult> GetMyNotificationsAsync()
    {
        var customerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var list = await _notificationService.GetMyNotificationsAsync(customerId);
        
        return Ok(list);
    }

    //Só Admin pode criar
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateNotification( 
    [FromBody] CreateNotificationRequest request )
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

        var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _notificationService.CreateNotificationAsync(request, adminId);

        return Created($"{result.Id}", result);
    }

    [HttpPut("Lida/{notificationId:guid}")]
    [Authorize(Roles = "Customers")]
    public async Task<IActionResult> MarkAsRead(Guid notificationId)
    {
        var customerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var sucess = await _notificationService.MarkAsReadAsync(notificationId, customerId);

        if(!sucess)
        return NotFound();

        return NoContent();
    }

}