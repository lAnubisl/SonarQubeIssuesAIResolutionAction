using System.Globalization;

namespace SonarCopilotFix.Helpers;

public sealed class TextLogger : ILogger
{
    public void Info(string message) => Write("info", message);
    public void Warn(string message) => Write("warning", message);
    public void Error(string message) => Write("error", message);
    public void Error(string message, Exception? exception) => Write("error", message, exception);

    private static void Write(string level, string message, Exception? exception = null)
    {
        string timestamp = DateTimeOffset.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
        string exceptionPart = exception is null
            ? ""
            : $" | {exception.GetType().Name}: {exception.Message}";
        Console.WriteLine($"{timestamp} | {level} | {message}{exceptionPart}");
    }



}
