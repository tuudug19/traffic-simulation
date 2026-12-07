
using TrafficSimulation.Models;

namespace TrafficSimulation.Core;

public class Simulation
{
    public int Step { get; private set; }

    private readonly Intersection intersection;

    private readonly Dictionary<int,
        List<(RoadDirection direction, Vehicle vehicle)>>
        arrivalSchedule;

    public Simulation()
    {
        Step = 0;
        intersection = new Intersection();

        arrivalSchedule = new();

        ScheduleVehicle(1, RoadDirection.North, "N1");
        ScheduleVehicle(1, RoadDirection.South, "S1");

        ScheduleVehicle(2, RoadDirection.North, "N2");
        ScheduleVehicle(2, RoadDirection.East, "E1");

        ScheduleVehicle(3, RoadDirection.West, "W1");
        ScheduleVehicle(3, RoadDirection.South, "S2");

        ScheduleVehicle(4, RoadDirection.East, "E2");
        ScheduleVehicle(5, RoadDirection.North, "N3");

        ScheduleVehicle(6, RoadDirection.West, "W2");
        ScheduleVehicle(7, RoadDirection.South, "S3");
    }

    private void ScheduleVehicle(
        int step,
        RoadDirection direction,
        string id)
    {
        if (!arrivalSchedule.ContainsKey(step))
            arrivalSchedule[step] = new();

        Vehicle vehicle = new Vehicle(
            id,
            VehicleType.Normal,
            step
        );

        arrivalSchedule[step].Add((direction, vehicle));
    }

    private void GenerateArrivals()
    {
        if (!arrivalSchedule.ContainsKey(Step))
            return;

        foreach (var arrival in arrivalSchedule[Step])
        {
            intersection.AddVehicle(
                arrival.direction,
                arrival.vehicle
            );

            Console.WriteLine(
                $"  {arrival.vehicle} arrived on {arrival.direction}"
            );
        }
    }

    public void RunStep()
    {
        Step++;

        Console.WriteLine("\n================================");
        Console.WriteLine($"STEP {Step}");
        Console.WriteLine("================================");

        foreach (var road in intersection.Roads.Values)
        {
            road.ResetStepCounter();
        }

        GenerateArrivals();

        intersection.Controller.DisplayStatus();

        intersection.ProcessTraffic();

        GenerateReport();

        intersection.Controller.AdvanceStep();
    }

    private void GenerateReport()
    {
        Console.WriteLine("\n--- STEP REPORT ---");

        foreach (var road in intersection.Roads.Values)
        {
            Console.WriteLine(
                $"{road.Direction,-7} | " +
                $"Crossed: {road.CrossedThisStep,-3} | " +
                $"Waiting: {road.WaitingVehicles.Count,-3} | " +
                $"Total crossed: {road.TotalCrossed}"
            );
        }
    }

    public void Run(int numberOfSteps)
    {
        for (int i = 0; i < numberOfSteps; i++)
        {
            RunStep();
        }
    }
}
