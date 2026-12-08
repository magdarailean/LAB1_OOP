class ConfigException : Exception
{
    public ConfigException(string message) : base(message)
    {
    }
}

class InvalidCarException : Exception
{
    public InvalidCarException(string message) : base(message)
    {
    }
}

class QueueFullException : Exception
{
    public QueueFullException(string message) : base(message)
    {
    }
}

class NoStationException : Exception
{
    public NoStationException(string message) : base(message)
    {
    }
}
