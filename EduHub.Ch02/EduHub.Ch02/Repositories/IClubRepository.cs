using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public interface IClubRepository
{
    void Add(Club club);
    Club? GetById(Guid id);
    IReadOnlyCollection<Club> GetAll();
}
