using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public sealed class ReportService(IReportStrategy strategy)
{
    public string Generate(IReadOnlyCollection<Club> clubs) => strategy.Generate(clubs);
}
