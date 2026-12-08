enum LogLevel
{
    TRACE,
    INFO,
    WARN,
    ERROR
}

class Logger
{
    private readonly string name;
    private readonly LogLevel level;
    private readonly Formatter formatter;
    private readonly Sink sink;

    public Logger(string name, LogLevel level, Formatter formatter, Sink sink)
    {
        this.name = name;
        this.level = level;
        this.formatter = formatter;
        this.sink = sink;
    }

    public void Log(LogLevel msgLevel, string message)
    {
        if (msgLevel < level)
            return;

        string line = formatter.FormatLine(name, msgLevel, message);
        sink.Write(line);
    }
}
