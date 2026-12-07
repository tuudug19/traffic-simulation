
using TrafficSimulation.Models;
using TrafficSimulation.TrafficControl;

namespace TrafficSimulation.Core;

public class Intersection
{
    public Dictionary<RoadDirection, Road> Roads { get; }

    public TrafficController Controller { get; }

    public Intersection()
    {
        Roads = new Dictionary<RoadDirection, Road>
        {
            { RoadDirection.North, new Road(RoadDirection.North) },
            { RoadDirection.South, new Road(RoadDirection.South) },
            { RoadDirection.East, new Road(RoadDirection.East) },
            { RoadDirection.West, new Road(RoadDirection.West) }
        };

        Controller = new TrafficController();
    }

    public void AddVehicle(
        RoadDirection direction,
        Vehicle vehicle)
    {
        Roads[direction].AddVehicle(vehicle);
    }

    public void ProcessTraffic()
    {
        foreach (var road in Roads.Values)
        {
            if (Controller.CanCross(road.Direction))
            {
                road.CrossVehicle();
            }
        }
    }
}
