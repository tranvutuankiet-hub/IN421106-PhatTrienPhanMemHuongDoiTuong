using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Notifications;

public sealed class NotificationServiceFactory(IAppLogger logger) : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(logger),
        NotificationChannel.Sms => new SmsNotificationService(logger),
        NotificationChannel.Slack => new SlackNotificationService(logger),
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel.")
    };
}
