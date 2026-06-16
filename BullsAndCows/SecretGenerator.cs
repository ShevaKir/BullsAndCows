namespace BullsAndCows;

public static class SecretGenerator
{
    private static Random _random = new Random();

    public static int[] Generate(int length)
    {
        int[] generatedNumbers = new int[length];

        for (int i = 0; i < generatedNumbers.Length; i++)
        {
            int number = _random.Next(1, 10);
            if (generatedNumbers.Contains(number))
            {
                i--;
            }
            else
            {
                generatedNumbers[i] = number;
            }
        }

        return generatedNumbers;
    }
}