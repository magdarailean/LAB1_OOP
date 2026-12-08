using System.Text.Json;

interface Formatter
{
    string FormatLine(string name, LogLevel level, string message);
}

class PatternFormatter : Formatter
{
    private readonly string pattern;

    public PatternFormatter(string pattern)
    {
        this.pattern = pattern;
    }

    public string FormatLine(string name, LogLevel level, string message)
    {
        string output = "";
        string time = DateTime.Now.ToString("HH:mm:ss");

        for (int i = 0; i < pattern.Length; i++)
        {
            if (pattern[i] == '%' && i + 1 < pattern.Length)
            {
                char token = pattern[i + 1];
                if (token == 't')
                    output += time;
                else if (token == 'l')
                    output += level.ToString();
                else if (token == 'n')
                    output += name;
                else if (token == 'm')
                    output += message;
                else
                {
                    output += pattern[i];
                    continue;
                }
                i++;
            }
            else
                output += pattern[i];
        }
        return output;
    }
}

class JsonFormatter : Formatter
{
    public string FormatLine(string name, LogLevel level, string message)
    {
        return JsonSerializer.Serialize(new
        {
            time = DateTime.Now.ToString("HH:mm:ss"),
            level = level.ToString(),
            logger = name,
            message = message
        });
    }
}
