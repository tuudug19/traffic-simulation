
using TrafficSimulation.Models;

namespace TrafficSimulation.Models;

public class Road
{
    public RoadDirection Direction { get; }

    public CircularQueue<Vehicle> WaitingVehicles { get; }

    public int TotalCrossed { get; private set; }

    public int CrossedThisStep { get; private set; }

    public Road(RoadDirection direction)
    {
        Direction = direction;
        WaitingVehicles = new CircularQueue<Vehicle>(100);
    }

    public void AddVehicle(Vehicle vehicle)
    {
        WaitingVehicles.Enqueue(vehicle);
    }

    public void CrossVehicle()
    {
        if (WaitingVehicles.IsEmpty())
            return;

        Vehicle vehicle = WaitingVehicles.Dequeue();

        TotalCrossed++;
        CrossedThisStep++;

        Console.WriteLine(
            $"  {vehicle} crossed from {Direction}"
        );
    }

    public void ResetStepCounter()
    {
        CrossedThisStep = 0;
    }
}
