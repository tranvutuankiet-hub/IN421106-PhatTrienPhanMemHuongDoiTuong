using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Notifications;

public sealed class EmailNotifier(IAppLogger logger, string recipient) : IEventObserver
{
    public void OnEventCreated(Event item) => logger.Log($"[email] To {recipient}: New event '{item.Title}'");
}
