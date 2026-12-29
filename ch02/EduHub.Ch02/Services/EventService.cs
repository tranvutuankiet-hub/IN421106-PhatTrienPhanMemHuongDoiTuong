using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public class EventService
{
    private readonly List<Event> _events = new();
    private readonly List<IEventObserver> _observers = new();
    private readonly IClubReader _clubs;

    public EventService(IClubReader clubs) => _clubs = clubs;

    public void Subscribe(IEventObserver observer) => _observers.Add(observer);

    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _clubs.GetById(clubId) ?? throw new InvalidOperationException("Không tìm thấy CLB.");
        var ev = new Event { ClubId = clubId, Title = title, Date = date };
        _events.Add(ev);

        foreach (var o in _observers.ToList())
            o.OnEventCreated(ev, club);

        return ev;
    }

    public IReadOnlyList<Event> GetByClub(Guid clubId)
        => _events.Where(e => e.ClubId == clubId).ToList();
}