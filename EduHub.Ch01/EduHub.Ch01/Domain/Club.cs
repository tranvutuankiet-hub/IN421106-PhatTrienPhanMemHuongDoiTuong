namespace EduHub.Ch01.Domain;

/// <summary>
/// ??i di?n cho câu l?c b? và danh sách thành viên tr?c thu?c.
/// </summary>
public sealed class Club
{
    private readonly List<Member> _members = [];

    private Club(Guid id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    /// <summary>??nh danh duy nh?t c?a câu l?c b?.</summary>
    public Guid Id { get; private set; }

    /// <summary>Tên câu l?c b?.</summary>
    public string Name { get; private set; }

    /// <summary>Mô t? câu l?c b?.</summary>
    public string Description { get; private set; }

    /// <summary>Danh sách ch? ??c các thành viên c?a câu l?c b?.</summary>
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    /// <summary>T?o câu l?c b? m?i.</summary>
    /// <param name="name">Tên câu l?c b?.</param>
    /// <param name="description">Mô t? câu l?c b?.</param>
    /// <returns>Câu l?c b? m?i.</returns>
    /// <exception cref="ArgumentException">Tên ho?c mô t? không h?p l?.</exception>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên câu l?c b? không ???c ?? tr?ng.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Mô t? câu l?c b? không ???c ?? tr?ng.", nameof(description));
        }

        return new Club(Guid.NewGuid(), name.Trim(), description.Trim());
    }

    /// <summary>Thêm thành viên vào câu l?c b?.</summary>
    /// <param name="member">Thành viên c?n thêm.</param>
    /// <exception cref="ArgumentNullException">Thành viên không ???c null.</exception>
    /// <exception cref="InvalidOperationException">Thành viên ?ã có trong câu l?c b?.</exception>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (_members.Any(existing => existing.Id == member.Id))
        {
            throw new InvalidOperationException("Thành viên ?ã t?n t?i trong câu l?c b?.");
        }

        _members.Add(member);
    }
}
