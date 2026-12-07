using TrafficSimulation.Models;

namespace TrafficSimulation.TrafficControl;

public enum TrafficPhase
{
    NorthSouthGreen,
    NorthSouthYellow,
    AllRedToEastWest,
    EastWestGreen,
    EastWestYellow,
    AllRedToNorthSouth
}

public class TrafficController
{
    private TrafficPhase currentPhase = TrafficPhase.NorthSouthGreen;
    private int elapsedSteps;

    public int GreenLightDuration { get; }
    public int YellowDuration { get; } = 1;
    public int AllRedDuration { get; } = 1;
    public TrafficPhase CurrentPhase => currentPhase;

    public TrafficController(int greenLightDuration)
    {
        if (greenLightDuration <= 0)
            throw new ArgumentOutOfRangeException(nameof(greenLightDuration));
        GreenLightDuration = greenLightDuration;
    }

    public bool CanCross(RoadDirection direction)
    {
        if (currentPhase == TrafficPhase.NorthSouthGreen)
            return direction is RoadDirection.North or RoadDirection.South;
        if (currentPhase == TrafficPhase.EastWestGreen)
            return direction is RoadDirection.East or RoadDirection.West;
        return false;
    }

    public void AdvanceStep()
    {
        elapsedSteps++;
        int duration = currentPhase switch
        {
            TrafficPhase.NorthSouthGreen or TrafficPhase.EastWestGreen => GreenLightDuration,
            TrafficPhase.NorthSouthYellow or TrafficPhase.EastWestYellow => YellowDuration,
            _ => AllRedDuration
        };

        if (elapsedSteps < duration)
            return;

        currentPhase = currentPhase switch
        {
            TrafficPhase.NorthSouthGreen => TrafficPhase.NorthSouthYellow,
            TrafficPhase.NorthSouthYellow => TrafficPhase.AllRedToEastWest,
            TrafficPhase.AllRedToEastWest => TrafficPhase.EastWestGreen,
            TrafficPhase.EastWestGreen => TrafficPhase.EastWestYellow,
            TrafficPhase.EastWestYellow => TrafficPhase.AllRedToNorthSouth,
            _ => TrafficPhase.NorthSouthGreen
        };
        elapsedSteps = 0;
    }

    public void DisplayStatus() => Console.WriteLine($"Traffic phase: {CurrentPhase}");
}