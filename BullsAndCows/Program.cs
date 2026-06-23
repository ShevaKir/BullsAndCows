namespace BullsAndCows;

class Program
{
    static void Main(string[] args)
    {
        Game game = new Game(SecretGenerator.Generate(4));
        int attempts = 0;

        while (true)
        {
            int[] user = UI.ReadNumbers();
            attempts++;

            BullsCowsResult result = game.CheckCombination(user);

            
            Console.SetCursorPosition(0, 5);
            Console.WriteLine($"Bulls: {result.Bulls}, Cows: {result.Cows}   ");

            if (game.IsWin(user))
            {
                Console.SetCursorPosition(0, 6);
                Console.WriteLine($"You win! Attempts: {attempts}");
                break;
            }
        }

        Console.CursorVisible = true;
    }
}