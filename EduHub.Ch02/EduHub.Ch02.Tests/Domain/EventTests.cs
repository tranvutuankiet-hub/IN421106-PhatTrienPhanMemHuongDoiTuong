using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests.Domain;

public sealed class EventTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesEvent()
    {
        // Arrange
        var clubId = Guid.NewGuid();
        var startsAt = DateTimeOffset.UtcNow;

        // Act
        var item = new Event(clubId, "Workshop", startsAt);

        // Assert
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.Equal(clubId, item.ClubId);
        Assert.Equal("Workshop", item.Title);
        Assert.Equal(startsAt, item.StartsAt);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(150)]
    public void Constructor_AcceptsTitleAtLengthBoundaries(int length)
    {
        // Arrange
        var title = new string('E', length);

        // Act
        var item = new Event(Guid.NewGuid(), title, DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(title, item.Title);
    }

    [Fact]
    public void Constructor_WithEmptyClubId_ThrowsArgumentException()
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentException>(() => new Event(Guid.Empty, "Workshop", DateTimeOffset.UtcNow));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_WithBlankTitle_ThrowsArgumentException(string title)
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentException>(() => new Event(Guid.NewGuid(), title, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Constructor_WithDefaultStartTime_ThrowsArgumentException()
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentException>(() => new Event(Guid.NewGuid(), "Workshop", default));
    }
}
