using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;
using Xunit;

namespace EduHub.Ch02.Tests.Patterns;

public sealed class PatternTests
{
    [Fact]
    public void NotificationFactory_CreatesServiceForEveryChannel()
    {
        // Arrange
        var factory = new NotificationServiceFactory(new TestLogger());

        // Act
        var services = Enum.GetValues<NotificationChannel>().Select(factory.Create).ToArray();

        // Assert
        Assert.Equal(Enum.GetValues<NotificationChannel>(), services.Select(service => service.Channel));
    }

    [Fact]
    public void NotificationFactory_WithUnknownChannel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var factory = new NotificationServiceFactory(new TestLogger());

        // Act, Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => factory.Create((NotificationChannel)999));
    }

    [Fact]
    public void LoggingClubRepository_LogsBeforeDelegatingAdd()
    {
        // Arrange
        var logger = new TestLogger();
        var repository = new LoggingClubRepository(new InMemoryClubRepository(), logger);
        var club = new Club("Robotics");

        // Act
        repository.Add(club);

        // Assert
        Assert.Contains(logger.Messages, message => message.StartsWith("[repo] Add club Robotics", StringComparison.Ordinal));
        Assert.Same(club, repository.GetById(club.Id));
    }

    [Fact]
    public void CsvReportStrategy_ReturnsHeaderAndClubRow()
    {
        // Arrange
        var clubs = new[] { new Club("Robotics") };
        var service = new ReportService(new CsvReportStrategy());

        // Act
        var report = service.Generate(clubs);

        // Assert
        Assert.Equal($"Club,MemberCount{Environment.NewLine}\"Robotics\",0", report);
    }

    [Fact]
    public void EventService_NotifiesObserversAfterCreatingEvent()
    {
        // Arrange
        var clubRepository = new InMemoryClubRepository();
        var club = new Club("Robotics");
        clubRepository.Add(club);
        var observer = new RecordingObserver();
        var service = new EventService(new InMemoryEventRepository(), clubRepository);
        service.AddObserver(observer);

        // Act
        var created = service.CreateEvent(club.Id, "Demo", DateTimeOffset.UtcNow);

        // Assert
        Assert.Same(created, observer.Received);
        Assert.Contains(created, service.GetEvents());
    }

    [Fact]
    public void EventService_UnknownClub_ThrowsInvalidOperationException()
    {
        // Arrange
        var service = new EventService(new InMemoryEventRepository(), new InMemoryClubRepository());

        // Act, Assert
        Assert.Throws<InvalidOperationException>(() => service.CreateEvent(Guid.NewGuid(), "Demo", DateTimeOffset.UtcNow));
    }

    private sealed class TestLogger : IAppLogger
    {
        public List<string> Messages { get; } = [];
        public void Log(string message) => Messages.Add(message);
    }

    private sealed class RecordingObserver : IEventObserver
    {
        public Event? Received { get; private set; }
        public void OnEventCreated(Event item) => Received = item;
    }
}
