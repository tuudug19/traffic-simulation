namespace TrafficSimulation.Models;

public class Road
{
    public const int DefaultQueueCapacity = 1000;

    public RoadDirection Direction { get; }
    public CircularQueue<Vehicle> WaitingVehicles { get; }
    public int TotalArrived { get; private set; }
    public int TotalCrossed { get; private set; }
    public int TotalWaitingStepsOfPassedVehicles { get; private set; }
    public int TotalAmbulancesArrived { get; private set; }
    public int TotalAmbulancesCrossed { get; private set; }
    public int RejectedArrivals { get; private set; }
    public int CrossedThisStep { get; private set; }
    public int GreenSteps { get; private set; }

    public double AverageWaitingTime =>
        TotalCrossed == 0 ? 0.0 : (double)TotalWaitingStepsOfPassedVehicles / TotalCrossed;

    public double AverageVehiclesPerGreenStep =>
        GreenSteps == 0 ? 0.0 : (double)TotalCrossed / GreenSteps;

    public Road(RoadDirection direction, int queueCapacity = DefaultQueueCapacity)
    {
        Direction = direction;
        WaitingVehicles = new CircularQueue<Vehicle>(queueCapacity);
    }

    public bool AddVehicle(Vehicle vehicle)
    {
        if (WaitingVehicles.IsFull())
        {
            RejectedArrivals++;
            return false;
        }

        WaitingVehicles.Enqueue(vehicle);
        TotalArrived++;
        if (vehicle.IsPriority)
            TotalAmbulancesArrived++;
        return true;
    }

    public void ResetStepCounter() => CrossedThisStep = 0;
    public void RecordGreenStep() => GreenSteps++;

    public int ProcessVehicles(
        int throughput,
        Action<Vehicle> onVehicleCrossed,
        bool priorityVehiclesOnly = false)
    {
        int crossed = 0;
        while (crossed < throughput && !WaitingVehicles.IsEmpty())
        {
            Vehicle? priorityVehicle = WaitingVehicles.DequeueFirst(vehicle => vehicle.IsPriority);
            if (priorityVehiclesOnly && priorityVehicle is null)
                break;

            Vehicle vehicle = priorityVehicle ?? WaitingVehicles.Dequeue();
            TotalCrossed++;
            TotalWaitingStepsOfPassedVehicles += vehicle.WaitingSteps;
            if (vehicle.IsPriority)
                TotalAmbulancesCrossed++;

            CrossedThisStep++;
            crossed++;
            onVehicleCrossed(vehicle);
        }

        return crossed;
    }

    public void IncrementWaitingTimeForQueuedVehicles(int currentStep)
    {
        // A vehicle arriving during this step has not yet spent a full
        // simulation step waiting. Count only steps after its arrival step.
        foreach (Vehicle vehicle in WaitingVehicles.ToArray())
        {
            if (vehicle.ArrivalStep < currentStep)
                vehicle.WaitingSteps++;
        }
    }
}