using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

public sealed class LoggingClubRepository(IClubRepository inner, IAppLogger logger) : IClubRepository
{
    public void Add(Club club)
    {
        logger.Log($"[repo] Add club {club.Name}");
        inner.Add(club);
    }

    public Club? GetById(Guid id)
    {
        logger.Log($"[repo] Get club {id}");
        return inner.GetById(id);
    }

    public IReadOnlyCollection<Club> GetAll()
    {
        logger.Log("[repo] Get all clubs");
        return inner.GetAll();
    }
}
