namespace EduHub.Ch02.Logging;

public sealed class ConsoleLogger : IAppLogger
{
    public void Log(string message) => Console.WriteLine(message);
}
