using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public sealed class InMemoryClubRepository : IClubRepository
{
    private readonly Dictionary<Guid, Club> _clubs = [];

    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        if (!_clubs.TryAdd(club.Id, club))
            throw new InvalidOperationException("Club already exists.");
    }

    public Club? GetById(Guid id) => _clubs.GetValueOrDefault(id);
    public IReadOnlyCollection<Club> GetAll() => _clubs.Values.ToArray();
}
