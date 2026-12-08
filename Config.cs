class Config
{
    private readonly Dictionary<string, string> values = new Dictionary<string, string>();
    private readonly List<string> keys = new List<string>();
    private readonly string folder;

    private Config(string folder)
    {
        this.folder = folder;
    }

    public static Config Load(string path)
    {
        if (!File.Exists(path))
            throw new ConfigException($"Config file not found: {path}");

        Config config = new Config(Path.GetDirectoryName(Path.GetFullPath(path))!);
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line == "" || line.StartsWith("#"))
                continue;

            int equals = line.IndexOf('=');
            if (equals <= 0)
                throw new ConfigException($"Config line {i + 1}: expected key = value");

            string key = line.Substring(0, equals).Trim();
            string value = line.Substring(equals + 1).Trim();
            if (key == "")
                throw new ConfigException($"Config line {i + 1}: empty key");

            if (!config.values.ContainsKey(key))
                config.keys.Add(key);
            config.values[key] = value;
        }
        return config;
    }

    public string? this[string key]
    {
        get { return Get(key); }
    }

    public string GetOr(string key, string defaultValue)
    {
        return Get(key) ?? defaultValue;
    }

    public string? Get(string key)
    {
        if (values.TryGetValue(key, out string? value))
            return value;
        return null;
    }

    public string this[string key, string defaultValue]
    {
        get { return GetOr(key, defaultValue); }
    }

    public List<string> GetStationKeys()
    {
        List<string> result = new List<string>();
        for (int i = 0; i < keys.Count; i++)
        {
            if (keys[i].StartsWith("station."))
                result.Add(keys[i]);
        }
        return result;
    }

    public string ResolvePath(string path)
    {
        return Path.Combine(folder, path);
    }
}
