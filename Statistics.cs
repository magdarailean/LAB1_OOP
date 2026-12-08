using System.Text.Json;

class Statistics
{
    public int Total { get; set; }
    public int Rejected { get; set; }
    public int Unserved { get; set; }
    public int Served { get; set; }
    public int Electric { get; set; }
    public int Gas { get; set; }
    public int People { get; set; }
    public int Robots { get; set; }
    public int Dining { get; set; }
    public int NotDining { get; set; }
    public int PeopleDining { get; set; }
    public int RobotDining { get; set; }
    public long ElectricConsumption { get; set; }
    public long GasConsumption { get; set; }

    public string ToJson(int? seed, bool indented)
    {
        Dictionary<string, object> result = new Dictionary<string, object>();
        if (seed.HasValue)
            result.Add("SEED", seed.Value);
        result.Add("TOTAL", Total);
        result.Add("REJECTED", Rejected);
        result.Add("ELECTRIC", Electric);
        result.Add("GAS", Gas);
        result.Add("PEOPLE", People);
        result.Add("ROBOTS", Robots);
        result.Add("DINING", Dining);
        result.Add("NOT_DINING", NotDining);
        result.Add("DINING_BY", new { PEOPLE = PeopleDining, ROBOTS = RobotDining });
        result.Add("CONSUMPTION", new { ELECTRIC = ElectricConsumption, GAS = GasConsumption });
        result.Add("SERVED", Served);
        result.Add("UNSERVED", Unserved);
        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = indented });
    }
}
