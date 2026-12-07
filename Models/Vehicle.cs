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
    public string Id { get; }
    public VehicleType Type { get; }
    public int ArrivalStep { get; }
    public int WaitingSteps { get; set; }
    public bool IsPriority => Type == VehicleType.Ambulance;

    public Vehicle(string id, VehicleType type, int arrivalStep)
    {
        Id = id;
        Type = type;
        ArrivalStep = arrivalStep;
        WaitingSteps = 0;
    }

    public override string ToString() => $"{Id} ({Type})";
}