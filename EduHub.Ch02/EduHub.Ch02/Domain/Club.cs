namespace EduHub.Ch02.Domain;

public sealed class Club
{
    private readonly List<Member> _members = [];

    public Club(string name)
    {
        Id = Guid.NewGuid();
        Rename(name);
    }

    public Guid Id { get; }
    public string Name { get; private set; } = string.Empty;
    public IReadOnlyCollection<Member> Members => _members.AsReadOnly();

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Club name is required.", nameof(name));
        if (name.Length > 100)
            throw new ArgumentOutOfRangeException(nameof(name), "Club name cannot exceed 100 characters.");

        Name = name.Trim();
    }

    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (_members.Any(existing => existing.Id == member.Id))
            throw new InvalidOperationException("Member is already in this club.");

        _members.Add(member);
    }
}
