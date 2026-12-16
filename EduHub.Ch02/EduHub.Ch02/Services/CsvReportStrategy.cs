using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public sealed class CsvReportStrategy : IReportStrategy
{
    public string Generate(IReadOnlyCollection<Club> clubs)
    {
        var rows = new List<string> { "Club,MemberCount" };
        rows.AddRange(clubs.Select(club => $"\"{club.Name.Replace("\"", "\"\"", StringComparison.Ordinal)}\",{club.Members.Count}"));
        return string.Join(Environment.NewLine, rows);
    }
}
