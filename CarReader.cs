using System.Text.Json;

interface CarReader
{
    List<Car> Read(string path);
}

class LinesCarReader : CarReader
{
    private readonly Logger logger;
    private readonly Statistics stats;

    public LinesCarReader(Logger logger, Statistics stats)
    {
        this.logger = logger;
        this.stats = stats;
    }

    public List<Car> Read(string path)
    {
        List<Car> cars = new List<Car>();
        string[] lines = File.ReadAllLines(path);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line == "" || line.StartsWith("#"))
                continue;

            stats.Total++;
            try
            {
                string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                Car car = CarParser.Parse(words);
                cars.Add(car);
                logger.Log(LogLevel.TRACE, $"Read car {car.Id}");
            }
            catch (InvalidCarException e)
            {
                stats.Rejected++;
                logger.Log(LogLevel.ERROR, $"Line {i + 1}: {e.Message}");
            }
        }
        return cars;
    }
}

class JsonCarReader : CarReader
{
    private readonly Logger logger;
    private readonly Statistics stats;

    public JsonCarReader(Logger logger, Statistics stats)
    {
        this.logger = logger;
        this.stats = stats;
    }

    public List<Car> Read(string path)
    {
        List<Car> cars = new List<Car>();
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
        if (document.RootElement.ValueKind != JsonValueKind.Array)
            throw new InvalidCarException("Expected a JSON array of cars");

        for (int i = 0; i < document.RootElement.GetArrayLength(); i++)
        {
            JsonElement item = document.RootElement[i];
            stats.Total++;
            try
            {
                string[] words = {
                    ReadField(item, "id"), ReadField(item, "type"),
                    ReadField(item, "passengers"), ReadField(item, "isDining"),
                    ReadField(item, "consumption")
                };
                Car car = CarParser.Parse(words);
                cars.Add(car);
                logger.Log(LogLevel.TRACE, $"Read car {car.Id}");
            }
            catch (InvalidCarException e)
            {
                stats.Rejected++;
                logger.Log(LogLevel.ERROR, $"JSON car {stats.Total}: {e.Message}");
            }
        }
        return cars;
    }

    private string ReadField(JsonElement item, string name)
    {
        if (item.ValueKind != JsonValueKind.Object || !item.TryGetProperty(name, out JsonElement value))
            return "missing";
        if (value.ValueKind == JsonValueKind.Null)
            return "null";
        return value.ToString();
    }
}

static class CarParser
{
    public static Car Parse(string[] words)
    {
        string id = words.Length > 0 ? words[0] : "unknown";
        if (words.Length != 5)
            throw new InvalidCarException($"Car {id}: expected 5 fields, got {words.Length}");

        if (!int.TryParse(words[0], out int carId) || carId <= 0)
            throw new InvalidCarException($"Car {id}: invalid id");

        if (!Enum.TryParse(words[1], out CarType type) ||
            !Enum.IsDefined(type) || type.ToString() != words[1])
            throw new InvalidCarException($"Car {id}: unknown type {words[1]}");

        if (!Enum.TryParse(words[2], out Passengers passengers) ||
            !Enum.IsDefined(passengers) || passengers.ToString() != words[2])
            throw new InvalidCarException($"Car {id}: invalid passengers {words[2]}");

        if (!bool.TryParse(words[3], out bool isDining))
            throw new InvalidCarException($"Car {id}: invalid dining value {words[3]}");

        if (!int.TryParse(words[4], out int consumption) || consumption < 0)
            throw new InvalidCarException($"Car {id}: invalid consumption {words[4]}");

        return new Car(carId, type, passengers, isDining, consumption);
    }
}
