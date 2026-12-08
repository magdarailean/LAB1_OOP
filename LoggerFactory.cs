class LoggerFactory
{
    private readonly LogLevel level;
    private readonly Formatter formatter;
    private readonly Sink sink;
    private readonly List<string> warnings = new List<string>();

    public LoggerFactory(Config config)
    {
        string levelText = ReadSetting(config, "log.level", "INFO");
        if (!Enum.TryParse(levelText, out LogLevel parsed) ||
            !Enum.IsDefined(parsed) || parsed.ToString() != levelText)
            throw new ConfigException($"Unknown log level: {levelText}");
        level = parsed;

        string format = ReadSetting(config, "log.format", "pattern");
        if (format == "pattern")
            formatter = new PatternFormatter(ReadSetting(config, "log.pattern", "[%l] %n: %m"));
        else if (format == "json" || format == "structured")
            formatter = new JsonFormatter();
        else
            throw new ConfigException($"Unknown log format: {format}");

        List<Sink> sinks = new List<Sink>();
        string[] names = ReadSetting(config, "log.sinks", "console").Split(',');
        for (int i = 0; i < names.Length; i++)
        {
            string name = names[i].Trim();
            if (name == "console")
                sinks.Add(new ConsoleSink());
            else if (name == "file")
            {
                string path = ReadSetting(config, "log.file", "app.log");
                if (string.IsNullOrWhiteSpace(path))
                    throw new ConfigException("log.file cannot be empty");
                sinks.Add(new FileSink(config.ResolvePath(path)));
            }
            else
                throw new ConfigException($"Unknown log sink: {name}");
        }

        if (sinks.Count == 1)
            sink = sinks[0];
        else
            sink = new MultiSink(sinks);
    }

    private string ReadSetting(Config config, string key, string defaultValue)
    {
        if (config[key] == null)
            warnings.Add($"Missing {key}, using {defaultValue}");
        return config[key, defaultValue];
    }

    public Logger Create(string name)
    {
        return new Logger(name, level, formatter, sink);
    }

    public void LogWarnings()
    {
        Logger logger = Create("Config");
        for (int i = 0; i < warnings.Count; i++)
            logger.Log(LogLevel.WARN, warnings[i]);
    }
}
