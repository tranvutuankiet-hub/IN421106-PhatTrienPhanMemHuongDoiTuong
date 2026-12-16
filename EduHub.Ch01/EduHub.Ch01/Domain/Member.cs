using System.Net.Mail;

namespace EduHub.Ch01.Domain;

/// <summary>
/// ??i di?n cho m?t thành viên c?a câu l?c b?.
/// </summary>
public sealed class Member
{
    private Member(Guid id, string fullName, string email, DateTimeOffset createdAt)
    {
        Id = id;
        FullName = fullName;
        Email = email;
        CreatedAt = createdAt;
    }

    /// <summary>??nh danh duy nh?t c?a thành viên.</summary>
    public Guid Id { get; private set; }

    /// <summary>H? và tên thành viên.</summary>
    public string FullName { get; private set; }

    /// <summary>??a ch? email c?a thành viên.</summary>
    public string Email { get; private set; }

    /// <summary>Th?i ?i?m t?o h? s? thành viên.</summary>
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>T?o h? s? thành viên sau khi xác th?c d? li?u ??u vào.</summary>
    /// <param name="fullName">H? và tên thành viên.</param>
    /// <param name="email">??a ch? email h?p l?.</param>
    /// <returns>Thành viên m?i.</returns>
    /// <exception cref="ArgumentException">H? tên ho?c email không h?p l?.</exception>
    public static Member Create(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("H? tên không ???c ?? tr?ng.", nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email không ???c ?? tr?ng.", nameof(email));
        }

        try
        {
            var address = new MailAddress(email.Trim());
            if (!string.Equals(address.Address, email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Email không h?p l?.", nameof(email));
            }
        }
        catch (FormatException exception)
        {
            throw new ArgumentException("Email không h?p l?.", nameof(email), exception);
        }

        return new Member(Guid.NewGuid(), fullName.Trim(), email.Trim(), DateTimeOffset.UtcNow);
    }
}
