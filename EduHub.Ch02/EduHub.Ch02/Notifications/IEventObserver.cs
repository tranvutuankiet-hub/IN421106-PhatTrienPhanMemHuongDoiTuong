using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Notifications;

public interface IEventObserver
{
    void OnEventCreated(Event item);
}
