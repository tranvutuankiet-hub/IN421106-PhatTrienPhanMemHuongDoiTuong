using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public sealed class InMemoryEventRepository : IEventRepository
{
    private readonly Dictionary<Guid, Event> _events = [];

    public void Add(Event item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (!_events.TryAdd(item.Id, item))
            throw new InvalidOperationException("Event already exists.");
    }

    public IReadOnlyCollection<Event> GetAll() => _events.Values.ToArray();
}
