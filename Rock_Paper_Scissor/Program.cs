using System;
namespace rock_paper_scissors
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to Rock, Paper, Scissors!");
            // Game logic will be implemented here in the future
            string player;
            string computer;
            bool playAgain = true;

            while( playAgain )
            {
                player = "";
                computer = "";

                Random random = new Random();

                while (player != "rock" && player != "paper" && player != "scissors")
                {

                    Console.WriteLine("Enter your choice (rock, paper, scissors): ");
                    player = Console.ReadLine().ToLower();
                }
                
                switch (random.Next(0, 3))
                {
                    case 0:
                        computer = "Rock";
                        break;
                    case 1:
                        computer = "Paper";
                        break;
                    case 2:
                        computer = "Scissors";
                        break;
                }
                Console.WriteLine($"You chose: {player}");
                Console.WriteLine($"Computer chose: {computer}");

                switch(player)
                {
                    case "rock":
                        if (computer == "Rock")
                        {
                            Console.WriteLine("It's a tie!");
                        }
                        else if (computer == "Paper")
                        {
                            Console.WriteLine("Computer wins!");
                        }
                        else
                        {
                            Console.WriteLine("You win!");
                        }
                        break;
                    case "paper":
                        if (computer == "Rock")
                        {
                            Console.WriteLine("You win!");
                        }
                        else if (computer == "Paper")
                        {
                            Console.WriteLine("It's a tie!");
                        }
                        else
                        {
                            Console.WriteLine("Computer wins!");
                        }
                        break;
                    case "scissors":
                        if (computer == "Rock")
                        {
                            Console.WriteLine("Computer wins!");
                        }
                        else if (computer == "Paper")
                        {
                            Console.WriteLine("You win!");
                        }
                        else
                        {
                            Console.WriteLine("It's a tie!");
                        }
                        break;
                }
                Console.WriteLine("Do you want to play again? (y/n): ");
                string response = Console.ReadLine().ToLower();
                if (response != "y")
                {
                    playAgain = false;
                }

                
            }
            Console.WriteLine("Thanks for playing!");
        }
    }
}