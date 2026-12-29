using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Repositories;

public class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = new();

    public void Add(Club club) => _clubs.Add(club);
    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();
    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
}