using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly Dictionary<Guid, Member> _members = [];

    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (!_members.TryAdd(member.Id, member))
            throw new InvalidOperationException("Member already exists.");
    }

    public IReadOnlyCollection<Member> GetAll() => _members.Values.ToArray();
}
