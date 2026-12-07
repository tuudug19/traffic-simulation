using TrafficSimulation.Models;
using TrafficSimulation.TrafficControl;

namespace TrafficSimulation.Core;

public class Intersection
{
    public Dictionary<RoadDirection, Road> Roads { get; }
    public TrafficController Controller { get; }

    public Intersection(int greenLightDuration)
    {
        Roads = Enum.GetValues<RoadDirection>().ToDictionary(
            direction => direction,
            direction => new Road(direction));
        Controller = new TrafficController(greenLightDuration);
    }

    public bool AddVehicle(RoadDirection direction, Vehicle vehicle) =>
        Roads[direction].AddVehicle(vehicle);
}