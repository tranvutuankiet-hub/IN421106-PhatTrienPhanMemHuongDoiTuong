using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Notifications;

public sealed class EmailNotificationService(IAppLogger logger) : INotificationService
{
    public NotificationChannel Channel => NotificationChannel.Email;
    public void Send(string recipient, string message) => logger.Log($"[Email] To {recipient}: {message}");
}
