namespace EduHub.Ch01.Domain;

/// <summary>
/// ??i di?n cho s? ki?n do m?t câu l?c b? t? ch?c.
/// </summary>
public sealed class Event
{
    private readonly List<Registration> _registrations = [];

    private Event(Guid id, Guid clubId, string title, int capacity, DateTimeOffset startTime)
    {
        Id = id;
        ClubId = clubId;
        Title = title;
        Capacity = capacity;
        StartTime = startTime;
    }

    /// <summary>??nh danh duy nh?t c?a s? ki?n.</summary>
    public Guid Id { get; private set; }

    /// <summary>??nh danh câu l?c b? t? ch?c.</summary>
    public Guid ClubId { get; private set; }

    /// <summary>Tên s? ki?n.</summary>
    public string Title { get; private set; }

    /// <summary>S?c ch?a t?i ?a c?a s? ki?n.</summary>
    public int Capacity { get; private set; }

    /// <summary>Th?i ?i?m b?t ??u s? ki?n.</summary>
    public DateTimeOffset StartTime { get; private set; }

    /// <summary>Danh sách ch? ??c các ??ng ký tham gia s? ki?n.</summary>
    public IReadOnlyList<Registration> Registrations => _registrations.AsReadOnly();

    /// <summary>T?o s? ki?n m?i sau khi ki?m tra d? li?u.</summary>
    /// <param name="clubId">??nh danh câu l?c b? t? ch?c.</param>
    /// <param name="title">Tên s? ki?n.</param>
    /// <param name="capacity">S?c ch?a l?n h?n không.</param>
    /// <param name="startTime">Th?i ?i?m b?t ??u.</param>
    /// <returns>S? ki?n m?i.</returns>
    /// <exception cref="ArgumentException">Thông tin s? ki?n không h?p l?.</exception>
    public static Event Create(Guid clubId, string title, int capacity, DateTimeOffset startTime)
    {
        if (clubId == Guid.Empty)
        {
            throw new ArgumentException("Mã câu l?c b? không h?p l?.", nameof(clubId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Tên s? ki?n không ???c ?? tr?ng.", nameof(title));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "S?c ch?a ph?i l?n h?n 0.");
        }

        if (startTime == default)
        {
            throw new ArgumentException("Th?i ?i?m b?t ??u không h?p l?.", nameof(startTime));
        }

        return new Event(Guid.NewGuid(), clubId, title.Trim(), capacity, startTime);
    }

    /// <summary>??ng ký thành viên tham gia s? ki?n n?u còn ch?.</summary>
    /// <param name="member">Thành viên ??ng ký.</param>
    /// <returns>??ng ký m?i ? tr?ng thái ch? xác nh?n.</returns>
    /// <exception cref="ArgumentNullException">Thành viên không ???c null.</exception>
    /// <exception cref="InvalidOperationException">S? ki?n ?ã ?? ch? ho?c thành viên ?ã ??ng ký.</exception>
    public Registration Register(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (_registrations.Count(r => r.Status != RegistrationStatus.Cancelled) >= Capacity)
        {
            throw new InvalidOperationException("S? ki?n ?ã ?? s?c ch?a.");
        }

        if (_registrations.Any(r => r.MemberId == member.Id && r.Status != RegistrationStatus.Cancelled))
        {
            throw new InvalidOperationException("Thành viên ?ã ??ng ký s? ki?n này.");
        }

        var registration = Registration.Create(Id, member.Id);
        _registrations.Add(registration);
        return registration;
    }
}
