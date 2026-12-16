using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public sealed class ConsoleReportStrategy : IReportStrategy
{
    public string Generate(IReadOnlyCollection<Club> clubs)
    {
        var report = string.Join(Environment.NewLine, clubs.Select(club => $"{club.Name}: {club.Members.Count} member(s)"));
        Console.WriteLine(report);
        return report;
    }
}
