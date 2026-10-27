
using System;

class Program
{
    static void Main()
    {
        Random random = new Random();
        string playAgain = "yes";

        while (playAgain.ToLower() == "yes")
        {
            string secretCode = random.Next(0, 10000)
                                    .ToString("D4");

            int attempts = 0;
            int maxAttempts = 10;
            bool cracked = false;

            Console.WriteLine("\nCrack the 4-digit secret code!");

            while (attempts < maxAttempts)
            {
                Console.Write("Enter a 4-digit code: ");
                string guess = Console.ReadLine() ?? "";

                if (guess.Length != 4)
                {
                    Console.WriteLine("Enter exactly 4 digits!");
                    continue;
                }

                bool valid = true;

                foreach (char digit in guess)
                {
                    if (!char.IsDigit(digit))
                    {
                        valid = false;
                        break;
                    }
                }

                if (!valid)
                {
                    Console.WriteLine("Digits only, please!");
                    continue;
                }

                attempts++;

                int correctPositions = 0;

                for (int i = 0; i < 4; i++)
                {
                    if (guess[i] == secretCode[i])
                    {
                        correctPositions++;
                    }
                }

                if (guess == secretCode)
                {
                    int score = (maxAttempts - attempts + 1) * 10;

                    Console.WriteLine("Code cracked successfully!");
                    Console.WriteLine("Secret code: " + secretCode);
                    Console.WriteLine("Attempts used: " + attempts);
                    Console.WriteLine("Your score: " + score);

                    cracked = true;
                    break;
                }
                else
                {
                    Console.WriteLine("Correct positions: "
                                      + correctPositions);
                    Console.WriteLine("Attempts remaining: "
                                      + (maxAttempts - attempts));
                }
            }

            if (!cracked)
            {
                Console.WriteLine("Game over!");
                Console.WriteLine("Secret code was: " + secretCode);
                Console.WriteLine("Your score: 0");
            }

            Console.Write("Try a new code? (yes/no): ");
            playAgain = Console.ReadLine() ?? "no";
        }

        Console.WriteLine("Thanks for playing!");
    }
}
