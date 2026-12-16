namespace EduHub.Ch01.Domain;

/// <summary>
/// L?u nh?n di?n m?t l?n check-in c?a ??ng ký tham gia s? ki?n.
/// </summary>
public sealed class CheckIn
{
    private CheckIn(Guid id, Guid registrationId, string method, DateTimeOffset checkedInAt)
    {
        Id = id;
        RegistrationId = registrationId;
        Method = method;
        CheckedInAt = checkedInAt;
    }

    /// <summary>??nh danh duy nh?t c?a l?n check-in.</summary>
    public Guid Id { get; private set; }

    /// <summary>??nh danh ??ng ký ???c check-in.</summary>
    public Guid RegistrationId { get; private set; }

    /// <summary>Ph??ng th?c check-in, ví d? QR.</summary>
    public string Method { get; private set; }

    /// <summary>Th?i ?i?m check-in.</summary>
    public DateTimeOffset CheckedInAt { get; private set; }

    /// <summary>T?o b?n ghi check-in m?i.</summary>
    /// <param name="registrationId">??nh danh ??ng ký.</param>
    /// <param name="method">Ph??ng th?c check-in.</param>
    /// <returns>B?n ghi check-in m?i.</returns>
    /// <exception cref="ArgumentException">??nh danh ho?c ph??ng th?c không h?p l?.</exception>
    public static CheckIn Create(Guid registrationId, string method)
    {
        if (registrationId == Guid.Empty)
        {
            throw new ArgumentException("Mã ??ng ký không h?p l?.", nameof(registrationId));
        }

        if (string.IsNullOrWhiteSpace(method))
        {
            throw new ArgumentException("Ph??ng th?c check-in không ???c ?? tr?ng.", nameof(method));
        }

        return new CheckIn(Guid.NewGuid(), registrationId, method.Trim(), DateTimeOffset.UtcNow);
    }
}
