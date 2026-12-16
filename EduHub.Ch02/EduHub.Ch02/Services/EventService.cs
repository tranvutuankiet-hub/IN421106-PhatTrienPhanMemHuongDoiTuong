using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public sealed class EventService(IEventRepository events, IClubRepository clubs)
{
    private readonly List<IEventObserver> _observers = [];

    public void AddObserver(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
    }

    public Event CreateEvent(Guid clubId, string title, DateTimeOffset startsAt)
    {
        if (clubs.GetById(clubId) is null)
            throw new InvalidOperationException("Cannot create an event for an unknown club.");

        var item = new Event(clubId, title, startsAt);
        events.Add(item);
        foreach (var observer in _observers)
            observer.OnEventCreated(item);

        return item;
    }

    public IReadOnlyCollection<Event> GetEvents() => events.GetAll();
}
