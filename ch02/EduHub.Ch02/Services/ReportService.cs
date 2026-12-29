using EduHub.Ch02.Domain;
using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public class ReportService
{
    public string Generate(IReadOnlyList<ClubStat> stats, IReportStrategy strategy)
        => strategy.Render(stats);
}