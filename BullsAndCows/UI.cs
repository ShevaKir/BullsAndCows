namespace BullsAndCows;

public static class UI
{
    private static int[] numbers = { 0, 0, 0, 0 };
    private static int focusedNumber = 0;

    private const int Top = 2;
    private const int Start = 1;
    private const int Step = 2;

    public static void DrawNumbers()
    {
        Console.SetCursorPosition(0, Top);
        Console.Write("[");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i]);
            if (i != numbers.Length - 1)
            {
                Console.Write(" ");
            }
        }

        Console.Write("]");
    }

    public static void DrawSymbol(int number, char character)
    {
        Console.SetCursorPosition(number, Top - 1);
        Console.Write(character);
        Console.SetCursorPosition(number, Top + 1);
        Console.Write(character);
    }

    public static void DrawNumber(int index)
    {
        Console.SetCursorPosition(Start + index * Step, Top);
        Console.Write(numbers[index]);
    }

    public static void HandleKey(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                numbers[focusedNumber]++;
                if (numbers[focusedNumber] > 9)
                {
                    numbers[focusedNumber] = 0;
                }

                break;
            case ConsoleKey.DownArrow:
                numbers[focusedNumber]--;
                if (numbers[focusedNumber] < 0)
                {
                    numbers[focusedNumber] = 9;
                }

                break;
            case ConsoleKey.LeftArrow:
                if (focusedNumber > 0)
                {
                    focusedNumber--;
                }

                break;
            case ConsoleKey.RightArrow:
                if (focusedNumber < numbers.Length - 1)
                {
                    focusedNumber++;
                }

                break;
        }
    }

    public static int[] ReadNumbers()
    {
        Console.CursorVisible = false;
        DrawNumbers();
        DrawSymbol(Start + focusedNumber * Step, '*');

        while (true)
        {
            int oldFocus = focusedNumber;

            ConsoleKeyInfo button = Console.ReadKey(intercept: true);
            if (button.Key == ConsoleKey.F)
            {
                break;
            }
            
            DrawSymbol(Start + oldFocus * Step, ' ');
            HandleKey(button.Key);
            DrawNumber(focusedNumber);
            DrawSymbol(Start + focusedNumber * Step, '*');
        }

        Console.CursorVisible = true;
        return numbers;
    }
}