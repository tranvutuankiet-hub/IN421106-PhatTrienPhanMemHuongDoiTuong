namespace EduHub.Ch02.Domain;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClubId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    private readonly HashSet<Guid> _registeredMembers = new();
    private readonly HashSet<Guid> _checkedInMembers = new();

    public IReadOnlyCollection<Guid> RegisteredMembers => _registeredMembers;
    public IReadOnlyCollection<Guid> CheckedInMembers => _checkedInMembers;

    public void Register(Guid memberId)
    {
        _registeredMembers.Add(memberId);
    }

    public void CheckIn(Guid memberId)
    {
        if (!_registeredMembers.Contains(memberId))
            throw new InvalidOperationException("Thành viên chưa đăng ký nên không thể check-in.");

        _checkedInMembers.Add(memberId);
    }
}