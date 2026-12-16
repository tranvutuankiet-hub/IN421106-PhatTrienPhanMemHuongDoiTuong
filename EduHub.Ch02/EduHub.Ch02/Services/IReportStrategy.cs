using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

public interface IReportStrategy
{
    string Generate(IReadOnlyCollection<Club> clubs);
}
