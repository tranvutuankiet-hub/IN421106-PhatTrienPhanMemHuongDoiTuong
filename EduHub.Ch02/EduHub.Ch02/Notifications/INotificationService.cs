namespace EduHub.Ch02.Notifications;

public interface INotificationService
{
    NotificationChannel Channel { get; }
    void Send(string recipient, string message);
}
