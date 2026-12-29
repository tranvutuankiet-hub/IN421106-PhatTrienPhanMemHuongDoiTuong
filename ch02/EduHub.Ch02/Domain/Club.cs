namespace EduHub.Ch02.Domain;

public class Club
{
    public const int MaxMembers = 50;

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    private Club(Guid id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên CLB không được để trống.");
        if (name.Length > 100)
            throw new ArgumentException("Tên CLB không được vượt quá 100 ký tự.");

        return new Club(Guid.NewGuid(), name.Trim(), description.Trim());
    }

    public bool HasRoom(int currentMemberCount) => currentMemberCount < MaxMembers;
}