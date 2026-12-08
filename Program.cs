using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--test-queues")
        {
            QueueTests.Run();
            return;
        }

        string path = args.Length > 0 ? args[0] : "stations-good.conf";
        if (args.Length == 0 && !File.Exists(path))
            path = Path.Combine(AppContext.BaseDirectory, path);

        Logger? logger = null;
        try
        {
            Config config = Config.Load(path);
            LoggerFactory loggerFactory = new LoggerFactory(config);
            logger = loggerFactory.Create("Main");
            loggerFactory.LogWarnings();

            if (!int.TryParse(config.GetOr("serve.every", "5"), out int serveEvery) || serveEvery <= 0)
                throw new ConfigException("serve.every must be a positive integer");

            Statistics stats = new Statistics();
            StationFactory stationFactory = new StationFactory(stats, loggerFactory);
            List<CarStation> stations = new List<CarStation>();
            List<string> keys = config.GetStationKeys();

            for (int i = 0; i < keys.Count; i++)
            {
                string key = keys[i];
                try
                {
                    CarStation station = stationFactory.Create(key.Substring(8), config[key]!);
                    stations.Add(station);
                }
                catch (ConfigException e)
                {
                    // Skip invalid stations and keep the valid ones.
                    logger.Log(LogLevel.ERROR, e.Message);
                }
            }

            string input = config.GetOr("input", "cars.txt");
            string inputPath = config.ResolvePath(input);
            CarReader reader;
            Logger readerLogger = loggerFactory.Create("CarReader");
            if (Path.GetExtension(input).ToLowerInvariant() == ".txt")
                reader = new LinesCarReader(readerLogger, stats);
            else if (Path.GetExtension(input).ToLowerInvariant() == ".json")
                reader = new JsonCarReader(readerLogger, stats);
            else
                throw new ConfigException($"Unknown car file format: {input}");

            List<Car> cars = reader.Read(inputPath);
            Logger dispatcherLogger = loggerFactory.Create("Dispatcher");
            Dispatcher dispatcher = new Dispatcher(stations, serveEvery, dispatcherLogger);

            for (int i = 0; i < cars.Count; i++)
            {
                try
                {
                    dispatcher.Dispatch(cars[i]);
                }
                catch (NoStationException e)
                {
                    stats.Unserved++;
                    dispatcherLogger.Log(LogLevel.ERROR, e.Message);
                }
            }
            dispatcher.Finish();

            int? seed = null;
            if (int.TryParse(config["seed"], out int seedValue))
                seed = seedValue;
            logger.Log(LogLevel.INFO, "Final stats: " + stats.ToJson(seed, false));
            Console.WriteLine(stats.ToJson(seed, true));
        }
        catch (ConfigException e)
        {
            ReportError(logger, e.Message);
            Environment.ExitCode = 1;
        }
        catch (IOException e)
        {
            ReportError(logger, e.Message);
            Environment.ExitCode = 1;
        }
        catch (UnauthorizedAccessException e)
        {
            ReportError(logger, e.Message);
            Environment.ExitCode = 1;
        }
        catch (JsonException e)
        {
            ReportError(logger, "Invalid JSON file: " + e.Message);
            Environment.ExitCode = 1;
        }
        catch (InvalidCarException e)
        {
            ReportError(logger, e.Message);
            Environment.ExitCode = 1;
        }
    }

    static void ReportError(Logger? logger, string message)
    {
        if (logger == null)
        {
            Console.Error.WriteLine("ERROR: " + message);
            return;
        }
        try
        {
            logger.Log(LogLevel.ERROR, message);
        }
        catch (IOException)
        {
            Console.Error.WriteLine("ERROR: " + message);
        }
        catch (UnauthorizedAccessException)
        {
            Console.Error.WriteLine("ERROR: " + message);
        }
    }
}
