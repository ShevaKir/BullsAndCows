namespace BullsAndCows;

class Program
{
    static void Main(string[] args)
    {
        Game game = new Game(SecretGenerator.Generate(4));
        while (true)
        {
            int[] user = UI.ReadNumbers();

            BullsCowsResult bulls = game.CheckCombination(user);


            Console.WriteLine($"Bulls: {bulls.Bulls}, Cows: {bulls.Cows}");
        }
    }
}