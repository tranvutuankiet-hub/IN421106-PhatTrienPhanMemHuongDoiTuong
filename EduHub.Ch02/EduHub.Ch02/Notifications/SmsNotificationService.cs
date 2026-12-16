using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Notifications;

public sealed class SmsNotificationService(IAppLogger logger) : INotificationService
{
    public NotificationChannel Channel => NotificationChannel.Sms;
    public void Send(string recipient, string message) => logger.Log($"[Sms] To {recipient}: {message}");
}
