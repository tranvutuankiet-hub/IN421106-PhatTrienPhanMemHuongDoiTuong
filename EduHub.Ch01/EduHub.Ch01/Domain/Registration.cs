namespace EduHub.Ch01.Domain;

/// <summary>Tr?ng thái x? lý ??ng ký tham gia s? ki?n.</summary>
public enum RegistrationStatus
{
    /// <summary>??ng ký ?ang ch? câu l?c b? xác nh?n.</summary>
    Pending,
    /// <summary>??ng ký ?ã ???c xác nh?n.</summary>
    Confirmed,
    /// <summary>??ng ký ?ã b? h?y.</summary>
    Cancelled
}

/// <summary>
/// ??i di?n cho ??ng ký tham gia m?t s? ki?n c?a thành viên.
/// </summary>
public sealed class Registration
{
    private Registration(Guid id, Guid eventId, Guid memberId)
    {
        Id = id;
        EventId = eventId;
        MemberId = memberId;
        Status = RegistrationStatus.Pending;
    }

    /// <summary>??nh danh duy nh?t c?a ??ng ký.</summary>
    public Guid Id { get; private set; }

    /// <summary>??nh danh s? ki?n ???c ??ng ký.</summary>
    public Guid EventId { get; private set; }

    /// <summary>??nh danh thành viên ??ng ký.</summary>
    public Guid MemberId { get; private set; }

    /// <summary>Tr?ng thái hi?n t?i c?a ??ng ký.</summary>
    public RegistrationStatus Status { get; private set; }

    /// <summary>T?o ??ng ký m?i ? tr?ng thái ch? xác nh?n.</summary>
    /// <param name="eventId">??nh danh s? ki?n.</param>
    /// <param name="memberId">??nh danh thành viên.</param>
    /// <returns>??ng ký m?i.</returns>
    /// <exception cref="ArgumentException">M?t trong các ??nh danh r?ng.</exception>
    public static Registration Create(Guid eventId, Guid memberId)
    {
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("Mã s? ki?n không h?p l?.", nameof(eventId));
        }

        if (memberId == Guid.Empty)
        {
            throw new ArgumentException("Mã thành viên không h?p l?.", nameof(memberId));
        }

        return new Registration(Guid.NewGuid(), eventId, memberId);
    }

    /// <summary>Xác nh?n ??ng ký ?ang ch?.</summary>
    /// <exception cref="InvalidOperationException">??ng ký không ? tr?ng thái ch?.</exception>
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
        {
            throw new InvalidOperationException("Ch? có th? xác nh?n ??ng ký ?ang ch?.");
        }

        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>H?y ??ng ký ch?a b? h?y.</summary>
    /// <exception cref="InvalidOperationException">??ng ký ?ã b? h?y tr??c ?ó.</exception>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("??ng ký ?ã b? h?y.");
        }

        Status = RegistrationStatus.Cancelled;
    }
}
