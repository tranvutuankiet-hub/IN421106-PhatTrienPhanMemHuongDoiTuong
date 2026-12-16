namespace EduHub.Ch02.Domain;

public sealed class Event
{
    public Event(Guid clubId, string title, DateTimeOffset startsAt)
    {
        if (clubId == Guid.Empty)
            throw new ArgumentException("A club is required.", nameof(clubId));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Event title is required.", nameof(title));
        if (title.Length > 150)
            throw new ArgumentOutOfRangeException(nameof(title), "Event title cannot exceed 150 characters.");
        if (startsAt == default)
            throw new ArgumentException("Event start time is required.", nameof(startsAt));

        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title.Trim();
        StartsAt = startsAt;
    }

    public Guid Id { get; }
    public Guid ClubId { get; }
    public string Title { get; }
    public DateTimeOffset StartsAt { get; }
}
