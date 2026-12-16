namespace EduHub.Ch02.Logging;

public sealed class FileLogger(string filePath) : IAppLogger
{
    public void Log(string message) => File.AppendAllText(filePath, $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
}
