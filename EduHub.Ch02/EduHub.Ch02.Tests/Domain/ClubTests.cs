using EduHub.Ch02.Domain;
using Xunit;

namespace EduHub.Ch02.Tests.Domain;

public sealed class ClubTests
{
    [Fact]
    public void Constructor_WithValidName_CreatesClub()
    {
        // Arrange
        const string name = "Chess Club";

        // Act
        var club = new Club(name);

        // Assert
        Assert.NotEqual(Guid.Empty, club.Id);
        Assert.Equal(name, club.Name);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Constructor_AcceptsNameAtLengthBoundaries(int length)
    {
        // Arrange
        var name = new string('C', length);

        // Act
        var club = new Club(name);

        // Assert
        Assert.Equal(name, club.Name);
    }

    [Fact]
    public void Constructor_WithBlankName_ThrowsArgumentException()
    {
        // Arrange, Act, Assert
        Assert.Throws<ArgumentException>(() => new Club(" "));
    }

    [Fact]
    public void Constructor_WithNameOverMaximumLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var name = new string('C', 101);

        // Act, Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new Club(name));
    }

    [Fact]
    public void AddMember_AddsMemberToClub()
    {
        // Arrange
        var club = new Club("Chess Club");
        var member = new Member("Alex", "alex@example.com");

        // Act
        club.AddMember(member);

        // Assert
        Assert.Contains(member, club.Members);
    }
}
