
namespace TrafficSimulation.TrafficControl;

using TrafficSimulation.Models;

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
    private TrafficPhase currentPhase;
    private int elapsedSteps;

    private readonly Dictionary<TrafficPhase, int> durations;

    public TrafficPhase CurrentPhase => currentPhase;

    public TrafficController()
    {
        currentPhase = TrafficPhase.NorthSouthGreen;
        elapsedSteps = 0;

        durations = new Dictionary<TrafficPhase, int>
        {
            { TrafficPhase.NorthSouthGreen, 5 },
            { TrafficPhase.NorthSouthYellow, 2 },
            { TrafficPhase.AllRedToEastWest, 1 },
            { TrafficPhase.EastWestGreen, 5 },
            { TrafficPhase.EastWestYellow, 2 },
            { TrafficPhase.AllRedToNorthSouth, 1 }
        };
    }

    public bool CanCross(RoadDirection direction)
    {
        if (currentPhase == TrafficPhase.NorthSouthGreen)
        {
            return direction == RoadDirection.North ||
                   direction == RoadDirection.South;
        }

        if (currentPhase == TrafficPhase.EastWestGreen)
        {
            return direction == RoadDirection.East ||
                   direction == RoadDirection.West;
        }

        return false;
    }

    public void AdvanceStep()
    {
        elapsedSteps++;

        if (elapsedSteps >= durations[currentPhase])
        {
            ChangePhase();
        }
    }

    private void ChangePhase()
    {
        switch (currentPhase)
        {
            case TrafficPhase.NorthSouthGreen:
                currentPhase = TrafficPhase.NorthSouthYellow;
                break;

            case TrafficPhase.NorthSouthYellow:
                currentPhase = TrafficPhase.AllRedToEastWest;
                break;

            case TrafficPhase.AllRedToEastWest:
                currentPhase = TrafficPhase.EastWestGreen;
                break;

            case TrafficPhase.EastWestGreen:
                currentPhase = TrafficPhase.EastWestYellow;
                break;

            case TrafficPhase.EastWestYellow:
                currentPhase = TrafficPhase.AllRedToNorthSouth;
                break;

            case TrafficPhase.AllRedToNorthSouth:
                currentPhase = TrafficPhase.NorthSouthGreen;
                break;
        }

        elapsedSteps = 0;
    }

    public void DisplayStatus()
    {
        Console.WriteLine($"Traffic phase: {currentPhase}");
    }
}
