using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace breach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(@"
==============================
     HACKING TERMINAL v1.0
==============================

Rules:
- The program generates a secret 4-digit code.
- Your goal is to crack the code.
- After each guess you will see:
    > Correct digits
    > Correct positions
- Enter exactly 4 digits each turn.

Difficulties:
- 1. Easy   -> 10 attempts
- 2. Medium -> 6 attempts
- 3. Hard   -> 3 attempts
- 4. Gamba  -> 1 attempt (only for the true degens)

Good luck, hacker.
");
            int difficulty = 0;
            string[] difficulties = {"Easy", "Medium", "Hard", "Gamba"};
            int[] attempts = {10, 6, 3, 1};

            Console.WriteLine("Chose your difficulty (1/2/3/4):");
            do
            {
                difficulty = int.Parse(Console.ReadLine());

                if (difficulty < 1 || difficulty > 4)
                { 
                    Console.WriteLine("Invalid input!");
                }
            } while (difficulty < 1 || difficulty > 4);
            Console.WriteLine($"Difficluty selected: {difficulties[difficulty -1]}");

            Random random = new Random();
            int secret_code = random.Next(1000, 10000);
            string secret = Convert.ToString(secret_code);

            bool hacked = false;
            int current_attempts = attempts[difficulty-1];
            string guess = "";

            while (hacked == false && current_attempts > 0)
            {
                Console.WriteLine("Your guess:");
                do
                {
                    guess = Console.ReadLine();

                    if (Convert.ToInt32(guess) < 1000 || Convert.ToInt32(guess) > 9999)
                    {
                        Console.WriteLine("Invalid input!");
                    }
                } while (Convert.ToInt32(guess) < 999 || Convert.ToInt32(guess) > 10000);
                current_attempts--;
                int right_place = 0;
                int right_digit = 0;

                if (guess != secret)
                {

                    for (int n = 0; n <= secret.Length - 1; n++)
                    {
                        for (int i = 0; i <= guess.Length - 1; i++)
                        {
                            if (secret[n] == guess[i])
                            {
                                right_digit++;
                            }
                        };
                    };

                    for (int i = 0; i <= secret.Length - 1; i++)
                    {
                        if (secret[i] == guess[i])
                        { right_place++; };
                    }
                    Console.WriteLine($"Correct digits: {right_digit}");
                    Console.WriteLine($"Correct places: {right_place}");
                }

                else if (guess == secret)
                {
                    Console.WriteLine("YOU SUCCESSFULLY HACKED THE TERMINAL!!!");
                    hacked = true;
                };
            }
            Console.WriteLine("You ran out of attempts, and now the terminal is locked forever. Better luck next time.");

            Console.ReadKey();
        }
    }
}
