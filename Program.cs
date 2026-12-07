using TrafficSimulation.Configuration;
using TrafficSimulation.Core;
using TrafficSimulation.Models;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("========== TRAFFIC SIMULATION CONFIGURATION ==========");
        var configuration = new SimulationConfiguration
        {
            Seed = ReadLong("Random seed", 12345),
            TotalSteps = ReadInt("Total simulation steps", 100),
            GreenLightDuration = ReadInt("Green-light duration (steps)", 10),
            AmbulanceProbability = ReadProbability("Ambulance probability (%)", 5)
        };

        foreach (RoadDirection direction in Enum.GetValues<RoadDirection>())
        {
            RoadConfiguration road = configuration.Roads[direction];
            Console.WriteLine($"\n{direction.ToString().ToUpperInvariant()} ROAD");
            road.ArrivalProbability = ReadProbability("Vehicle arrival probability per step (%)", 30);
            road.Throughput = ReadInt("Maximum throughput while green (vehicles/step)", 1);
        }

        try
        {
            configuration.Validate();
            Console.WriteLine("\nStarting simulation with the configuration above...");
            var simulation = new Simulation(configuration);
            simulation.Run();
            Console.WriteLine("\nSimulation finished.");
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine($"Invalid configuration: {exception.Message}");
        }
    }

    private static long ReadLong(string label, long defaultValue)
    {
        Console.Write($"{label} [{defaultValue}]: ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? defaultValue :
            long.TryParse(input, out long value) ? value : ReadLong(label, defaultValue);
    }

    private static int ReadInt(string label, int defaultValue)
    {
        Console.Write($"{label} [{defaultValue}]: ");
        string? input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? defaultValue :
            int.TryParse(input, out int value) && value > 0 ? value : ReadInt(label, defaultValue);
    }

    private static double ReadProbability(string label, double defaultPercent)
    {
        Console.Write($"{label} [{defaultPercent:0.##}]: ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return defaultPercent / 100.0;
        if (double.TryParse(input, out double percent) && percent >= 0 && percent <= 100)
            return percent / 100.0;
        Console.WriteLine("Enter a percentage from 0 to 100.");
        return ReadProbability(label, defaultPercent);
    }
}