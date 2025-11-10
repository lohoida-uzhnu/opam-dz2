
namespace guessnumber_game;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Random random = new Random();
            int magicNumber = random.Next(1, 51);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Welcome to guess number game");
            Console.ResetColor();

            int attempts = 3;
            int attempsUsed = 1;

            while (attempts >= 1)
            {
                Console.Write("Enter x: ");
                int x = Convert.ToInt32(Console.ReadLine());

                if (x == magicNumber)
                {
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("Congrats, you guessed the number");

                    if (attempsUsed == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("You guessed the number on the first try!");
                    }
                    else
                    {
                        Console.WriteLine($"You guessed the number on the try: {attempsUsed}");
                    }
                    Console.ResetColor();
                    break;
                }

                attempts--;
                attempsUsed++;

                if (attempts == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Game over");
                    Console.ResetColor();
                    break;
                }

                if (x < magicNumber)
                {
                    Console.WriteLine("The magic number is higher");
                }
                else
                {
                    Console.WriteLine("The magic number is lower");
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Try again... (attempts: {attempts})");
                Console.ResetColor();
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("Do you want to play again? (y/n): ");
            string playAgain = Console.ReadLine().ToLower();
            
            if (playAgain != "y")
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Thanks for playing! Goodbye!");
                break;
            }
        }
    }
}

// created by kudaihashish
// github.com/lohoida-uzhnu