
namespace TrafficSimulation.Models;

public enum VehicleType
{
    Normal,
    Ambulance,
    FireTruck,
    Police
}

public enum RoadDirection
{
    North,
    South,
    East,
    West
}

public class Vehicle
{
    public string Id { get; set; }
    public VehicleType Type { get; set; }
    public int ArrivalStep { get; set; }

    public Vehicle(string id, VehicleType type, int arrivalStep)
    {
        Id = id;
        Type = type;
        ArrivalStep = arrivalStep;
    }

    public override string ToString()
    {
        return $"{Id} ({Type})";
    }
}
