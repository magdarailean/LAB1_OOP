interface Refuelable
{
    bool Accepts(CarType type);
    void Refuel(Car car);
}

class ElectricStation : Refuelable
{
    private readonly Statistics stats;
    private readonly Logger logger;

    public ElectricStation(Statistics stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(CarType type)
    {
        return type == CarType.ELECTRIC;
    }

    public void Refuel(Car car)
    {
        stats.Electric++;
        stats.ElectricConsumption += car.Consumption;
        logger.Log(LogLevel.INFO, $"Charging electric car {car.Id}");
    }
}

class GasStation : Refuelable
{
    private readonly Statistics stats;
    private readonly Logger logger;

    public GasStation(Statistics stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(CarType type)
    {
        return type == CarType.GAS;
    }

    public void Refuel(Car car)
    {
        stats.Gas++;
        stats.GasConsumption += car.Consumption;
        logger.Log(LogLevel.INFO, $"Refueling gas car {car.Id}");
    }
}
