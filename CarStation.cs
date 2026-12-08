class CarStation
{
    public string Name { get; }
    private readonly Queue<Car> queue;
    private readonly Refuelable fuel;
    private readonly Dineable dining;
    private readonly Statistics stats;
    private readonly Logger logger;

    public CarStation(string name, Queue<Car> queue, Refuelable fuel,
        Dineable dining, Statistics stats, Logger logger)
    {
        Name = name;
        this.queue = queue;
        this.fuel = fuel;
        this.dining = dining;
        this.stats = stats;
        this.logger = logger;
    }

    public bool CanServe(Car car)
    {
        if (!fuel.Accepts(car.Type))
            return false;
        if (car.IsDining && !dining.Accepts(car.Passengers))
            return false;
        return true;
    }

    public bool IsFull()
    {
        return queue.IsFull();
    }

    public void AddCar(Car car)
    {
        queue.Enqueue(car);
        logger.Log(LogLevel.TRACE, $"Car {car.Id} added to {Name}");
    }

    public void ServeCars()
    {
        int served = 0;
        while (!queue.IsEmpty())
        {
            Car car = queue.Dequeue();
            if (car.IsDining)
            {
                dining.ServeDinner(car);
                stats.Dining++;
            }
            else
                stats.NotDining++;

            fuel.Refuel(car);

            if (car.Passengers == Passengers.PEOPLE)
                stats.People++;
            else
                stats.Robots++;

            stats.Served++;
            served++;
        }
        if (served > 0)
            logger.Log(LogLevel.INFO, $"Station {Name} served {served} cars");
    }
}
