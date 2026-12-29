using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Patterns;

public class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;
    public LogNotifier(IAppLogger logger) => _logger = logger;

    public void OnEventCreated(Event ev, Club club)
        => _logger.Info($"[LOG] Event created: '{ev.Title}' ({club.Name})");
}

public class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notifier;
    private readonly string _recipient;

    public EmailNotifier(INotificationService notifier, string recipient)
    {
        _notifier = notifier;
        _recipient = recipient;
    }

    public void OnEventCreated(Event ev, Club club)
        => _notifier.Send(_recipient, $"New event '{ev.Title}'");
}