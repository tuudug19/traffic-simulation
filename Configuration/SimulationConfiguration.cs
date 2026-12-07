using TrafficSimulation.Models;

namespace TrafficSimulation.Configuration;

public sealed class RoadConfiguration
{
    public double ArrivalProbability { get; set; } = 0.30;
    public int Throughput { get; set; } = 1;
}

public sealed class SimulationConfiguration
{
    public long Seed { get; set; } = 12345;
    public int TotalSteps { get; set; } = 100;
    public int GreenLightDuration { get; set; } = 10;
    public double AmbulanceProbability { get; set; } = 0.05;
    public Dictionary<RoadDirection, RoadConfiguration> Roads { get; } =
        Enum.GetValues<RoadDirection>().ToDictionary(
            direction => direction,
            _ => new RoadConfiguration());

    public void Validate()
    {
        if (TotalSteps <= 0)
            throw new ArgumentOutOfRangeException(nameof(TotalSteps), "Total steps must be positive.");
        if (GreenLightDuration <= 0)
            throw new ArgumentOutOfRangeException(nameof(GreenLightDuration), "Green duration must be positive.");
        ValidateProbability(AmbulanceProbability, nameof(AmbulanceProbability));

        foreach (var (direction, road) in Roads)
        {
            ValidateProbability(road.ArrivalProbability, $"{direction} arrival probability");
            if (road.Throughput <= 0)
                throw new ArgumentOutOfRangeException(nameof(road.Throughput), $"{direction} throughput must be positive.");
        }
    }

    private static void ValidateProbability(double value, string name)
    {
        if (double.IsNaN(value) || value < 0.0 || value > 1.0)
            throw new ArgumentOutOfRangeException(name, "Probability must be between 0% and 100%.");
    }
}