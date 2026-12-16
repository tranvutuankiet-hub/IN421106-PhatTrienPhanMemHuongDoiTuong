using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Notifications;

public sealed class LogNotifier(IAppLogger logger) : IEventObserver
{
    public void OnEventCreated(Event item) => logger.Log($"[event] Created '{item.Title}' at {item.StartsAt:O}");
}
