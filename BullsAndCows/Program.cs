namespace BullsAndCows;

class Program
{
    static void Main(string[] args)
    {
        int[] generatedDigits = SecretGenerator.Generate(4);
        
        Game game = new Game(generatedDigits);
        
        int[] userNumbers = new []{ 1, 2, 3, 4 };
        
        BullsCowsResult result = game.CheckCombination(userNumbers);

        Console.WriteLine($"Bulls: {result.Bulls}, Cows: {result.Cows}");
    }
}