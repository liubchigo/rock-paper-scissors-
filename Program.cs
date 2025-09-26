using RockPaperScissors.Services;

namespace RockPaperScissors
{
    class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();
            builder.Services.AddScoped<IGameService, GameService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.MapRazorPages();
            app.MapBlazorHub();
            app.MapFallbackToPage("/_Host");

            app.Run();
        }
    }

    // Keep the old console game class for backwards compatibility
    public class Game
    {
        private int playerScore = 0;
        private int computerScore = 0;
        private readonly Random random = new Random();

        public void PlayGame()
        {
            Console.WriteLine("=== Rock-Paper-Scissors-Lizard-Spock Game ===");
            Console.WriteLine("Enter 'rock', 'paper', 'scissors', 'lizard', 'spock', or 'exit' to quit");
            Console.WriteLine("Rules: Rock crushes Lizard & Scissors | Paper covers Rock & disproves Spock");
            Console.WriteLine("       Scissors cuts Paper & decapitates Lizard | Lizard poisons Spock & eats Paper");
            Console.WriteLine("       Spock smashes Scissors & vaporizes Rock\n");

            while (true)
            {
                Console.Write("Your choice: ");
                string? input = Console.ReadLine()?.ToLower().Trim();

                if (input == "exit")
                {
                    DisplayFinalScore();
                    Console.WriteLine("Thanks for playing!");
                    break;
                }

                if (!IsValidChoice(input, out Services.GameChoice playerChoice))
                {
                    Console.WriteLine("Invalid choice! Please enter 'rock', 'paper', 'scissors', 'lizard', or 'spock'.\n");
                    continue;
                }

                Services.GameChoice computerChoice = GetComputerChoice();
                Console.WriteLine($"Computer chose: {computerChoice.ToString().ToLower()}");

                Services.GameResult result = DetermineWinner(playerChoice, computerChoice);
                DisplayRoundResult(result);
                UpdateScore(result);
                DisplayCurrentScore();
                Console.WriteLine();
            }
        }

        private bool IsValidChoice(string? input, out Services.GameChoice choice)
        {
            choice = Services.GameChoice.Rock;
            if (string.IsNullOrEmpty(input))
                return false;

            return input switch
            {
                "rock" => (choice = Services.GameChoice.Rock) == Services.GameChoice.Rock,
                "paper" => (choice = Services.GameChoice.Paper) == Services.GameChoice.Paper,
                "scissors" => (choice = Services.GameChoice.Scissors) == Services.GameChoice.Scissors,
                "lizard" => (choice = Services.GameChoice.Lizard) == Services.GameChoice.Lizard,
                "spock" => (choice = Services.GameChoice.Spock) == Services.GameChoice.Spock,
                _ => false
            };
        }

        private Services.GameChoice GetComputerChoice()
        {
            return (Services.GameChoice)random.Next(1, 6);
        }

        private Services.GameResult DetermineWinner(Services.GameChoice player, Services.GameChoice computer)
        {
            if (player == computer)
                return Services.GameResult.Tie;

            // Each choice beats exactly 2 others
            return (player, computer) switch
            {
                // Rock crushes Lizard and crushes Scissors
                (Services.GameChoice.Rock, Services.GameChoice.Lizard) => Services.GameResult.PlayerWins,
                (Services.GameChoice.Rock, Services.GameChoice.Scissors) => Services.GameResult.PlayerWins,
                
                // Paper covers Rock and disproves Spock
                (Services.GameChoice.Paper, Services.GameChoice.Rock) => Services.GameResult.PlayerWins,
                (Services.GameChoice.Paper, Services.GameChoice.Spock) => Services.GameResult.PlayerWins,
                
                // Scissors cuts Paper and decapitates Lizard
                (Services.GameChoice.Scissors, Services.GameChoice.Paper) => Services.GameResult.PlayerWins,
                (Services.GameChoice.Scissors, Services.GameChoice.Lizard) => Services.GameResult.PlayerWins,
                
                // Lizard poisons Spock and eats Paper
                (Services.GameChoice.Lizard, Services.GameChoice.Spock) => Services.GameResult.PlayerWins,
                (Services.GameChoice.Lizard, Services.GameChoice.Paper) => Services.GameResult.PlayerWins,
                
                // Spock smashes Scissors and vaporizes Rock
                (Services.GameChoice.Spock, Services.GameChoice.Scissors) => Services.GameResult.PlayerWins,
                (Services.GameChoice.Spock, Services.GameChoice.Rock) => Services.GameResult.PlayerWins,
                
                _ => Services.GameResult.ComputerWins
            };
        }

        private void DisplayRoundResult(Services.GameResult result)
        {
            string message = result switch
            {
                Services.GameResult.PlayerWins => "You win this round!",
                Services.GameResult.ComputerWins => "Computer wins this round!",
                Services.GameResult.Tie => "It's a tie!",
                _ => "Unknown result"
            };
            Console.WriteLine(message);
        }

        private void UpdateScore(Services.GameResult result)
        {
            switch (result)
            {
                case Services.GameResult.PlayerWins:
                    playerScore++;
                    break;
                case Services.GameResult.ComputerWins:
                    computerScore++;
                    break;
            }
        }

        private void DisplayCurrentScore()
        {
            Console.WriteLine($"Score - You: {playerScore}, Computer: {computerScore}");
        }

        private void DisplayFinalScore()
        {
            Console.WriteLine("\n=== Final Score ===");
            Console.WriteLine($"You: {playerScore}");
            Console.WriteLine($"Computer: {computerScore}");
            
            if (playerScore > computerScore)
                Console.WriteLine("🎉 You won overall!");
            else if (computerScore > playerScore)
                Console.WriteLine("Computer won overall!");
            else
                Console.WriteLine("Overall tie game!");
        }
    }
}
