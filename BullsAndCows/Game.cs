namespace BullsAndCows;

public class Game
{
    private int[] _generatedNumbers;

    public Game(int[] generatedNumbers)
    {
        _generatedNumbers = generatedNumbers;
    }

    public BullsCowsResult CheckCombination(int[] userNumbers)
    {
        int bulls = 0;
        int cows = 0;

        for (int i = 0; i < _generatedNumbers.Length; i++)
        {
            if (userNumbers[i] == _generatedNumbers[i])
            {
                bulls++;
            }
            else if (_generatedNumbers.Contains(userNumbers[i]))
            {
                cows++;
            }
        }

        BullsCowsResult result = new BullsCowsResult(bulls, cows);

        return result;
    }

    public bool IsWin(int[] userNumbers)
    {
        BullsCowsResult result = CheckCombination(userNumbers);

        return result.Bulls == _generatedNumbers.Length;
    }
}