
using TrafficSimulation.Core;

class Program
{
    static void Main()
    {
        Simulation simulation = new Simulation();

        simulation.Run(15);

        Console.WriteLine("\nSimulation finished.");
    }
}
