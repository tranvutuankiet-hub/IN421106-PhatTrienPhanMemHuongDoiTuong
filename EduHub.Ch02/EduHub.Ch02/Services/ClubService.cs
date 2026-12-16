using EduHub.Ch02.Domain;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public sealed class ClubService(IClubRepository clubs)
{
    public Club CreateClub(string name)
    {
        var club = new Club(name);
        clubs.Add(club);
        return club;
    }

    public IReadOnlyCollection<Club> GetClubs() => clubs.GetAll();
}
