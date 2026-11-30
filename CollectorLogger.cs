public class CollectorLogger
{
    private readonly string _logFilePath;

    public CollectorLogger(string logFilePath = "collector.log")
    {
        _logFilePath = logFilePath;
    }

    public void Info(string message)
    {
        Write("INFO", message);
    }

    public void Warning(string message)
    {
        Write("WARNING", message);
    }

    public void Error(string message, Exception exception)
    {
        Write("ERROR", $"{message}: {exception}");
    }

    private void Write(string level, string message)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        File.AppendAllText(
            _logFilePath,
            $"{timestamp} {level} {message}{Environment.NewLine}");
    }
}