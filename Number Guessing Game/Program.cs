using System;
using System.Globalization;
namespace GuessingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Guessing Game!");
            Random random = new Random();
            bool playAgain = true;
            int min = 1;
            int max = 100;
            int userGuess;
            int guessCount;
            int number;
            string response;

            while( playAgain )
            {
                number = random.Next(min, max + 1);
                guessCount = 0;
                userGuess = 0;
                response = "";

                Console.WriteLine($"I have selected a number between {min} and {max}. Can you guess it?");

                while( userGuess != number )
                {
                    Console.WriteLine("Enter your guess:");
                    userGuess = Convert.ToInt32(Console.ReadLine());
                    guessCount++;

                    if( userGuess < number )
                    {
                        Console.WriteLine("Too low! Try again.");
                    }
                    else if( userGuess > number )
                    {
                        Console.WriteLine("Too high! Try again.");
                    }
                    else
                    {
                        Console.WriteLine($"Congratulations! You've guessed the number {number} in {guessCount} attempts.");
                    }

                    Console.WriteLine("Congraulations! You've guessed the number " + number + " in " + guessCount + " attempts.");
                }

                    Console.WriteLine("Do you want to play again? (y/n)");
                    response = Console.ReadLine().ToLower(CultureInfo.InvariantCulture);
                    if( response == "no" )
                    {
                        playAgain = false;
                        Console.WriteLine("Thank you for playing! Goodbye!");
                    }
                
            }

        }
    }
}