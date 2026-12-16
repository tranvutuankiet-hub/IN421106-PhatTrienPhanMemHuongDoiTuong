using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Notifications;

public sealed class SlackNotificationService(IAppLogger logger) : INotificationService
{
    public NotificationChannel Channel => NotificationChannel.Slack;
    public void Send(string recipient, string message) => logger.Log($"[Slack] To {recipient}: {message}");
}
