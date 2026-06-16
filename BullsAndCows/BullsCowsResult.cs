namespace BullsAndCows;

public class BullsCowsResult
{
    public int Bulls { get; }
    public int Cows { get; }

    public BullsCowsResult(int bulls, int cows)
    {
        Bulls = bulls;
        Cows = cows;
    }
}