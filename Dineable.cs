interface Dineable
{
    bool Accepts(Passengers passengers);
    void ServeDinner(Car car);
}

class PeopleDinner : Dineable
{
    private readonly Statistics stats;
    private readonly Logger logger;

    public PeopleDinner(Statistics stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(Passengers passengers)
    {
        return passengers == Passengers.PEOPLE;
    }

    public void ServeDinner(Car car)
    {
        stats.PeopleDining++;
        logger.Log(LogLevel.INFO, $"Serving dinner to people in car {car.Id}");
    }
}

class RobotDinner : Dineable
{
    private readonly Statistics stats;
    private readonly Logger logger;

    public RobotDinner(Statistics stats, Logger logger)
    {
        this.stats = stats;
        this.logger = logger;
    }

    public bool Accepts(Passengers passengers)
    {
        return passengers == Passengers.ROBOTS;
    }

    public void ServeDinner(Car car)
    {
        stats.RobotDining++;
        logger.Log(LogLevel.INFO, $"Serving dinner to robots in car {car.Id}");
    }
}

class NoDining : Dineable
{
    public bool Accepts(Passengers passengers)
    {
        return false;
    }

    public void ServeDinner(Car car)
    {
        // A station without a restaurant does nothing here.
    }
}
