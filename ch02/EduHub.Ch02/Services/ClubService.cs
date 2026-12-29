using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public class ClubService
{
    private readonly IClubRepository _clubs;
    private readonly INotificationService _notifier;
    private readonly IAppLogger _logger;

    public ClubService(IClubRepository clubs, INotificationService notifier, IAppLogger logger)
    {
        _clubs = clubs;
        _notifier = notifier;
        _logger = logger;
    }

    public Club CreateClub(string name, string description, string presidentEmail)
    {
        var club = Club.Create(name, description);
        _clubs.Add(club);
        _logger.Info($"Club created: {club.Name}");
        _notifier.Send(presidentEmail, $"Club '{club.Name}' created successfully!");
        return club;
    }
}