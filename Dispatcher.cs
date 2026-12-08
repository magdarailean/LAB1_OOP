class Dispatcher
{
    private readonly List<CarStation> stations;
    private readonly Logger logger;
    private readonly int serveEvery;
    private int processed;

    public Dispatcher(List<CarStation> stations, int serveEvery, Logger logger)
    {
        this.stations = stations;
        this.serveEvery = serveEvery;
        this.logger = logger;
    }

    public void Dispatch(Car car)
    {
        bool added = false;
        for (int i = 0; i < stations.Count; i++)
        {
            CarStation station = stations[i];
            if (!station.CanServe(car))
                continue;
            if (station.IsFull())
            {
                logger.Log(LogLevel.WARN, $"Station {station.Name} is full for car {car.Id}, trying next");
                continue;
            }

            station.AddCar(car);
            added = true;
            break;
        }

        processed++;
        if (processed % serveEvery == 0)
            Finish();

        if (!added)
            throw new NoStationException($"No station for car {car.Id}");
    }

    public void Finish()
    {
        for (int i = 0; i < stations.Count; i++)
            stations[i].ServeCars();
    }
}
