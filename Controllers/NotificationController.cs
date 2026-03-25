using Microsoft.AspNetCore.Mvc;
using MyEmailApi.Services;
using MyEmailApi.Notifications;

namespace MyEmailApi.Controllers
{
    [ApiController]
    [Route("api/notification")]
    public class NotificationController : ControllerBase
    {
        private readonly NotificationService _notificationService;

        public NotificationController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        
        [HttpPost("send")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationRequest request)
        {
            if (!Enum.TryParse<NotificationEvent>(request.EventType, out var eventType))
            {
                return BadRequest($"Invalid notification type: {request.EventType}");
            }

            await _notificationService.SendNotificationAsync(
                eventType,
                request.Email,
                request.Placeholders
            );

            return Ok(new
            {
                Message = $"Email sent successfully using template: {eventType}",
                To = request.Email
            });
        }
    }

    //  DTO
    public class NotificationRequest
    {
        public string EventType { get; set; } =string.Empty; 
        public string Email { get; set; } =string.Empty;    
        public Dictionary<string, string> Placeholders { get; set; } =new();
    }
}
