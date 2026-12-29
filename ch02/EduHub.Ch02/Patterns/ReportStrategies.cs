using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Patterns;

public class ConsoleReportStrategy : IReportStrategy
{
    public string Name => "Console";

    public string Render(IReadOnlyList<ClubStat> stats)
        => string.Join("\n", stats.Select(s =>
            $"Club: {s.ClubName} | Members: {s.Members} | Events: {s.Events} | Registered: {s.Registered} | CheckedIn: {s.CheckedIn}"));
}

public class CsvReportStrategy : IReportStrategy
{
    public string Name => "CSV";

    public string Render(IReadOnlyList<ClubStat> stats)
        => "Club,Members,Events,Registered,CheckedIn\n" +
           string.Join("\n", stats.Select(s =>
               $"\"{s.ClubName}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}"));
}