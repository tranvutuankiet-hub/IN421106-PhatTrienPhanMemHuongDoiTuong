using EduHub.Ch02.Interfaces;

namespace EduHub.Ch02.Services;

public class ConsoleLogger : IAppLogger
{
    public void Info(string message) => Console.WriteLine(message);
}