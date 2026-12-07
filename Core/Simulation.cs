using TrafficSimulation.Configuration;
using TrafficSimulation.Models;

namespace TrafficSimulation.Core;

public class Simulation
{
    private readonly SimulationConfiguration configuration;
    private readonly Dictionary<RoadDirection, DeterministicRandom> arrivalRandoms;
    private readonly Dictionary<RoadDirection, DeterministicRandom> ambulanceRandoms;
    private readonly Intersection intersection;
    private int nextVehicleId = 1;
    private int totalAmbulanceWaitingTime;
    private int totalAmbulancesCrossed;
    private int maximumAmbulanceWaitingTime;
    private int priorityInterventions;
    private RoadDirection? activePriorityRoad;

    public int Step { get; private set; }
    public SimulationConfiguration Configuration => configuration;

    public Simulation(SimulationConfiguration configuration)
    {
        this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        configuration.Validate();
        intersection = new Intersection(configuration.GreenLightDuration);

        arrivalRandoms = new Dictionary<RoadDirection, DeterministicRandom>();
        ambulanceRandoms = new Dictionary<RoadDirection, DeterministicRandom>();

        foreach (RoadDirection direction in Enum.GetValues<RoadDirection>())
        {
            ulong stream = (ulong)direction + 1UL;
            arrivalRandoms[direction] = new DeterministicRandom(
                DeterministicRandom.DeriveSeed(configuration.Seed, 0xA11A0000UL + stream));
            ambulanceRandoms[direction] = new DeterministicRandom(
                DeterministicRandom.DeriveSeed(configuration.Seed, 0xBABA0000UL + stream));
        }
    }

    private void GenerateArrivals()
    {
        foreach (RoadDirection direction in Enum.GetValues<RoadDirection>())
        {
            RoadConfiguration roadConfig = configuration.Roads[direction];
            if (arrivalRandoms[direction].NextDouble() >= roadConfig.ArrivalProbability)
                continue;

            bool isAmbulance =
                ambulanceRandoms[direction].NextDouble() < configuration.AmbulanceProbability;
            VehicleType type = isAmbulance ? VehicleType.Ambulance : VehicleType.Normal;
            var vehicle = new Vehicle($"V{nextVehicleId++}", type, Step);

            if (intersection.AddVehicle(direction, vehicle))
                Console.WriteLine($"  {vehicle} arrived on {direction}");
            else
                Console.WriteLine($"  {direction} queue full; arrival rejected.");
        }
    }

    private (RoadDirection Direction, Vehicle Vehicle)? FindHighestPriorityVehicle()
    {
        var candidates = intersection.Roads.Values
            .SelectMany(road => road.WaitingVehicles.ToArray()
                .Where(vehicle => vehicle.IsPriority)
                .Select(vehicle => (Direction: road.Direction, Vehicle: vehicle)))
            .OrderBy(item => item.Vehicle.ArrivalStep)
            .ThenBy(item => item.Direction)
            .ToArray();

        return candidates.Length == 0 ? null : candidates[0];
    }

    public void RunStep()
    {
        Step++;
        Console.WriteLine("\n================================");
        Console.WriteLine($"STEP {Step}");
        Console.WriteLine("================================");

        foreach (Road road in intersection.Roads.Values)
            road.ResetStepCounter();

        GenerateArrivals();
        // Count a full waiting step before service. Vehicles that arrived in
        // this same step are excluded by the ArrivalStep check in Road.
        foreach (Road road in intersection.Roads.Values)
            road.IncrementWaitingTimeForQueuedVehicles(Step);

        intersection.Controller.DisplayStatus();

        var priorityVehicle = FindHighestPriorityVehicle();
        if (priorityVehicle.HasValue)
        {
            RoadDirection priorityDirection = priorityVehicle.Value.Direction;
            if (activePriorityRoad != priorityDirection &&
                !intersection.Controller.CanCross(priorityDirection))
                priorityInterventions++;

            activePriorityRoad = priorityDirection;
            Console.WriteLine($"  EMERGENCY PRIORITY: {priorityDirection} road receives exclusive green.");
            intersection.Roads[priorityDirection].RecordGreenStep();
            // Serve the globally oldest waiting ambulance first. Passing only
            // one emergency vehicle per step preserves FIFO across approaches.
            ProcessRoad(priorityDirection, priorityVehiclesOnly: true, maxVehicles: 1);
            // Freeze the regular signal cycle while emergency service is active.
        }
        else
        {
            activePriorityRoad = null;
            foreach (RoadDirection direction in Enum.GetValues<RoadDirection>())
            {
                if (intersection.Controller.CanCross(direction))
                {
                    intersection.Roads[direction].RecordGreenStep();
                    ProcessRoad(direction);
                }
            }
            intersection.Controller.AdvanceStep();
        }

        GenerateStepReport();
    }

    private void ProcessRoad(
        RoadDirection direction,
        bool priorityVehiclesOnly = false,
        int? maxVehicles = null)
    {
        Road road = intersection.Roads[direction];
        int throughput = Math.Min(
            configuration.Roads[direction].Throughput,
            maxVehicles ?? int.MaxValue);

        road.ProcessVehicles(throughput, vehicle =>
        {
            Console.WriteLine($"  {vehicle} crossed from {direction} after {vehicle.WaitingSteps} waiting step(s)");
            if (vehicle.IsPriority)
            {
                totalAmbulancesCrossed++;
                totalAmbulanceWaitingTime += vehicle.WaitingSteps;
                maximumAmbulanceWaitingTime = Math.Max(maximumAmbulanceWaitingTime, vehicle.WaitingSteps);
            }
        }, priorityVehiclesOnly);
    }

    private void GenerateStepReport()
    {
        Console.WriteLine("\n--- STEP REPORT ---");
        foreach (RoadDirection direction in Enum.GetValues<RoadDirection>())
        {
            Road road = intersection.Roads[direction];
            Console.WriteLine(
                $"{direction,-7} | Passed: {road.CrossedThisStep,-3} | " +
                $"Waiting: {road.WaitingVehicles.Count,-4} | Total passed: {road.TotalCrossed}");
        }
    }

    public void Run(int numberOfSteps)
    {
        if (numberOfSteps <= 0)
            throw new ArgumentOutOfRangeException(nameof(numberOfSteps));
        for (int i = 0; i < numberOfSteps; i++)
            RunStep();
        GenerateFinalReport();
    }

    public void Run() => Run(configuration.TotalSteps);

    public void GenerateFinalReport()
    {
        Console.WriteLine("\n\n================ FINAL SIMULATION REPORT ================");
        Console.WriteLine($"Seed: {configuration.Seed}");
        Console.WriteLine($"Steps simulated: {Step}");
        Console.WriteLine($"Green duration: {configuration.GreenLightDuration} step(s)");
        Console.WriteLine($"Ambulance probability: {configuration.AmbulanceProbability:P1}");
        Console.WriteLine("\nROAD PERFORMANCE");

        int totalArrived = 0;
        int totalCrossed = 0;
        int totalRemaining = 0;
        int totalWaitingPassed = 0;
        int totalAmbulancesArrived = 0;
        int totalAmbulancesRemaining = 0;
        int totalGreenSteps = 0;

        foreach (RoadDirection direction in Enum.GetValues<RoadDirection>())
        {
            Road road = intersection.Roads[direction];
            totalArrived += road.TotalArrived;
            totalCrossed += road.TotalCrossed;
            totalRemaining += road.WaitingVehicles.Count;
            totalWaitingPassed += road.TotalWaitingStepsOfPassedVehicles;
            totalAmbulancesArrived += road.TotalAmbulancesArrived;
            totalAmbulancesRemaining += road.WaitingVehicles.ToArray().Count(vehicle => vehicle.IsPriority);
            totalGreenSteps += road.GreenSteps;

            Console.WriteLine($"\n{direction} ROAD");
            Console.WriteLine($"  Arrival probability: {configuration.Roads[direction].ArrivalProbability:P1}");
            Console.WriteLine($"  Configured throughput: {configuration.Roads[direction].Throughput} vehicle(s)/green step");
            Console.WriteLine($"  Green steps received: {road.GreenSteps}");
            Console.WriteLine($"  Vehicles arrived: {road.TotalArrived}");
            Console.WriteLine($"  Vehicles passed: {road.TotalCrossed}");
            Console.WriteLine($"  Actual throughput: {road.AverageVehiclesPerGreenStep:F2} vehicle(s)/green step");
            Console.WriteLine($"  Average waiting time (passed vehicles): {road.AverageWaitingTime:F2} steps");
            Console.WriteLine($"  Vehicles remaining: {road.WaitingVehicles.Count}");
            Console.WriteLine($"  Average current wait (remaining vehicles): " +
                $"{(road.WaitingVehicles.Count == 0 ? 0.0 : road.WaitingVehicles.ToArray().Average(vehicle => vehicle.WaitingSteps)):F2} steps");
            Console.WriteLine($"  Ambulances arrived/passed: {road.TotalAmbulancesArrived}/{road.TotalAmbulancesCrossed}");
            Console.WriteLine($"  Rejected arrivals (queue full): {road.RejectedArrivals}");
        }

        Console.WriteLine("\nOVERALL");
        Console.WriteLine($"  Vehicles arrived: {totalArrived}");
        Console.WriteLine($"  Vehicles passed: {totalCrossed}");
        Console.WriteLine($"  Vehicles remaining: {totalRemaining}");
        Console.WriteLine($"  Overall average waiting time (passed vehicles): " +
            $"{(totalCrossed == 0 ? 0.0 : (double)totalWaitingPassed / totalCrossed):F2} steps");
        Console.WriteLine($"  Total green-road steps (including emergency phases): {totalGreenSteps}");
        Console.WriteLine($"  Total ambulances generated: {totalAmbulancesArrived}");
        Console.WriteLine($"  Total ambulances passed: {totalAmbulancesCrossed}");
        Console.WriteLine($"  Ambulances remaining: {totalAmbulancesRemaining}");
        Console.WriteLine($"  Average ambulance waiting time: " +
            $"{(totalAmbulancesCrossed == 0 ? 0.0 : (double)totalAmbulanceWaitingTime / totalAmbulancesCrossed):F2} steps");
        Console.WriteLine($"  Maximum ambulance waiting time: {maximumAmbulanceWaitingTime} steps");
        Console.WriteLine($"  Priority interventions: {priorityInterventions}");
        Console.WriteLine("==========================================================");
    }
}