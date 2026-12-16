namespace EduHub.Ch02.Domain;

public sealed class Member
{
    public Member(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Member name is required.", nameof(name));
        if (name.Length > 100)
            throw new ArgumentOutOfRangeException(nameof(name), "Member name cannot exceed 100 characters.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@', StringComparison.Ordinal))
            throw new ArgumentException("A valid email address is required.", nameof(email));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = email.Trim();
    }

    public Guid Id { get; }
    public string Name { get; }
    public string Email { get; }
}
