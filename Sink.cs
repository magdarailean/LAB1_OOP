interface Sink
{
    void Write(string line);
}

class ConsoleSink : Sink
{
    public void Write(string line)
    {
        Console.WriteLine(line);
    }
}

class FileSink : Sink
{
    private readonly string path;

    public FileSink(string path)
    {
        this.path = path;
    }

    public void Write(string line)
    {
        File.AppendAllText(path, line + Environment.NewLine);
    }
}

class MultiSink : Sink
{
    private readonly List<Sink> sinks;

    public MultiSink(List<Sink> sinks)
    {
        this.sinks = sinks;
    }

    public void Write(string line)
    {
        for (int i = 0; i < sinks.Count; i++)
        {
            sinks[i].Write(line);
        }
    }
}
