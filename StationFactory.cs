class StationFactory
{
    private readonly Statistics stats;
    private readonly LoggerFactory loggerFactory;
    private readonly Logger logger;

    public StationFactory(Statistics stats, LoggerFactory loggerFactory)
    {
        this.stats = stats;
        this.loggerFactory = loggerFactory;
        logger = loggerFactory.Create("StationFactory");
    }

    public CarStation Create(string name, string line)
    {
        string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (name == "" || words.Length < 3 || words.Length > 4)
            throw new ConfigException($"Station {name}: expected fuel restaurant queue [capacity]");

        Logger stationLogger = loggerFactory.Create(name);
        Refuelable fuel;
        if (words[0] == "ELECTRIC")
            fuel = new ElectricStation(stats, stationLogger);
        else if (words[0] == "GAS")
            fuel = new GasStation(stats, stationLogger);
        else
            throw new ConfigException($"Station {name}: unknown fuel {words[0]}");

        Dineable dining;
        if (words[1] == "PEOPLE")
            dining = new PeopleDinner(stats, stationLogger);
        else if (words[1] == "ROBOTS")
            dining = new RobotDinner(stats, stationLogger);
        else if (words[1] == "NONE")
            dining = new NoDining();
        else
            throw new ConfigException($"Station {name}: unknown restaurant {words[1]}");

        int capacity = 8;
        if (words.Length == 4 && !int.TryParse(words[3], out capacity))
            throw new ConfigException($"Station {name}: invalid capacity {words[3]}");

        Queue<Car> queue;
        if (words[2] == "circular")
        {
            if (words.Length != 4 || capacity <= 0)
                throw new ConfigException($"Station {name}: circular queue needs a positive capacity");
            queue = new CircularQueue<Car>(capacity);
        }
        else if (words[2] == "linked")
        {
            if (words.Length == 4 && capacity < 0)
                throw new ConfigException($"Station {name}: invalid capacity");
            queue = new LinkedQueue<Car>();
        }
        else if (words[2] == "array")
        {
            if (capacity <= 0)
                throw new ConfigException($"Station {name}: array queue needs a positive capacity");
            queue = new ArrayQueue<Car>(capacity);
        }
        else
            throw new ConfigException($"Station {name}: unknown queue {words[2]}");

        logger.Log(LogLevel.INFO, $"Built station {name}: {words[0]}, {words[1]}, {words[2]}");
        return new CarStation(name, queue, fuel, dining, stats, stationLogger);
    }
}
