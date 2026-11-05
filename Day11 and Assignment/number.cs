
using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        string playAgain = "yes";

        while (playAgain.ToLower() == "yes")
        {
            int secretNumber = random.Next(1, 101);
            int attempts = 0;
            int maxAttempts = 7;
            bool won = false;

            Console.WriteLine("\nGuess the number between 1 and 100!");

            while (attempts < maxAttempts)
            {
                Console.Write("Enter your guess: ");
                int guess = Convert.ToInt32(Console.ReadLine());

                attempts++;

                if (guess == secretNumber)
                {
                    int score = (maxAttempts - attempts + 1) * 10;

                    Console.WriteLine("Correct! You won!");
                    Console.WriteLine("Attempts used: " + attempts);
                    Console.WriteLine("Your score: " + score);

                    won = true;
                    break;
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("Too high!");
                }
                else
                {
                    Console.WriteLine("Too low!");
                }

                Console.WriteLine("Attempts remaining: "
                                  + (maxAttempts - attempts));
            }

            if (!won)
            {
                Console.WriteLine("Game over!");
                Console.WriteLine("The number was: " + secretNumber);
                Console.WriteLine("Your score: 0");
            }

            Console.Write("Play another round? (yes/no): ");
            playAgain = Console.ReadLine() ?? "no";
        }

        Console.WriteLine("Thanks for playing!");
    }
}
