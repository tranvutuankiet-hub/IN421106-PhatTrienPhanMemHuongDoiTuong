using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Interfaces;

public interface IClubReader
{
    IReadOnlyList<Club> GetAll();
    Club? GetById(Guid id);
}

public interface IClubRepository : IClubReader
{
    void Add(Club club);
}