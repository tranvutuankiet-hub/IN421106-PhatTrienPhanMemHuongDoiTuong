using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public interface IEventRepository
{
    void Add(Event item);
    IReadOnlyCollection<Event> GetAll();
}
