public class Notification : EntityBase
{
    public Notification(string title, 
    string message, 
    ENotificationType type, 
    Guid createdForAdminId, 
    string? imageUrl, 
    Guid? productId, DateTime? eventDate)
    {
        Title = title;
        Message = message;
        Type = type;
        CreatedForAdminId = createdForAdminId;
        ImageUrl = imageUrl;
        ProductId = productId;
        EventDate = eventDate;
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        SendPush = true;
    }
    public string Title { get; set; } // ex: "Noite da Cuca"
    public string Message { get; set; } // "Hoje Cuca a 500kz até 22h"
    public ENotificationType Type { get; set; }
    public string? ImageUrl { get; set; } // foto do evento/produto
    public Guid? ProductId { get; set; } // se for sobre um produto específico
    public DateTime? EventDate { get; set; } // se for evento: dia 20/09 show ao vivo
    public bool SendPush { get; private set; } // manda push fora do app
    public Guid CreatedForAdminId { get; set; }

}