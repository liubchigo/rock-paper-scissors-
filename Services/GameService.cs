using System;

namespace RockPaperScissors.Services
{
    public enum GameChoice
    {
        Rock = 1,
        Paper = 2,
        Scissors = 3,
        Lizard = 4,
        Spock = 5
    }

    public enum GameResult
    {
        PlayerWins,
        ComputerWins,
        Tie
    }

    public class GameRound
    {
        public GameChoice PlayerChoice { get; set; }
        public GameChoice ComputerChoice { get; set; }
        public GameResult Result { get; set; }
        public DateTime PlayedAt { get; set; }
        public string ResultMessage { get; set; } = string.Empty;
    }

    public class GameState
    {
        public int PlayerScore { get; set; } = 0;
        public int ComputerScore { get; set; } = 0;
        public List<GameRound> GameHistory { get; set; } = new();
        public GameRound? LastRound { get; set; }
    }

    public interface IGameService
    {
        GameState GameState { get; }
        GameRound PlayRound(GameChoice playerChoice);
        void ResetGame();
        string GetChoiceDisplay(GameChoice choice);
        string GetGameRules();
    }

    public class GameService : IGameService
    {
        private readonly Random _random = new();
        
        public GameState GameState { get; private set; } = new();

        public GameRound PlayRound(GameChoice playerChoice)
        {
            var computerChoice = GetComputerChoice();
            var result = DetermineWinner(playerChoice, computerChoice);
            
            var round = new GameRound
            {
                PlayerChoice = playerChoice,
                ComputerChoice = computerChoice,
                Result = result,
                PlayedAt = DateTime.Now,
                ResultMessage = GetResultMessage(result, playerChoice, computerChoice)
            };

            UpdateScore(result);
            GameState.GameHistory.Add(round);
            GameState.LastRound = round;

            return round;
        }

        public void ResetGame()
        {
            GameState = new GameState();
        }

        public string GetChoiceDisplay(GameChoice choice)
        {
            return choice switch
            {
                GameChoice.Rock => "🗿 Rock",
                GameChoice.Paper => "📄 Paper",
                GameChoice.Scissors => "✂️ Scissors",
                GameChoice.Lizard => "🦎 Lizard",
                GameChoice.Spock => "🖖 Spock",
                _ => choice.ToString()
            };
        }

        public string GetGameRules()
        {
            return @"Rules: Rock crushes Lizard & Scissors | Paper covers Rock & disproves Spock
       Scissors cuts Paper & decapitates Lizard | Lizard poisons Spock & eats Paper
       Spock smashes Scissors & vaporizes Rock";
        }

        private GameChoice GetComputerChoice()
        {
            return (GameChoice)_random.Next(1, 6);
        }

        private GameResult DetermineWinner(GameChoice player, GameChoice computer)
        {
            if (player == computer)
                return GameResult.Tie;

            // Each choice beats exactly 2 others
            return (player, computer) switch
            {
                // Rock crushes Lizard and crushes Scissors
                (GameChoice.Rock, GameChoice.Lizard) => GameResult.PlayerWins,
                (GameChoice.Rock, GameChoice.Scissors) => GameResult.PlayerWins,
                
                // Paper covers Rock and disproves Spock
                (GameChoice.Paper, GameChoice.Rock) => GameResult.PlayerWins,
                (GameChoice.Paper, GameChoice.Spock) => GameResult.PlayerWins,
                
                // Scissors cuts Paper and decapitates Lizard
                (GameChoice.Scissors, GameChoice.Paper) => GameResult.PlayerWins,
                (GameChoice.Scissors, GameChoice.Lizard) => GameResult.PlayerWins,
                
                // Lizard poisons Spock and eats Paper
                (GameChoice.Lizard, GameChoice.Spock) => GameResult.PlayerWins,
                (GameChoice.Lizard, GameChoice.Paper) => GameResult.PlayerWins,
                
                // Spock smashes Scissors and vaporizes Rock
                (GameChoice.Spock, GameChoice.Scissors) => GameResult.PlayerWins,
                (GameChoice.Spock, GameChoice.Rock) => GameResult.PlayerWins,
                
                _ => GameResult.ComputerWins
            };
        }

        private string GetResultMessage(GameResult result, GameChoice playerChoice, GameChoice computerChoice)
        {
            if (result == GameResult.Tie)
                return "It's a tie!";

            if (result == GameResult.PlayerWins)
            {
                var reason = GetWinReason(playerChoice, computerChoice);
                return $"You win! {reason}";
            }

            var computerReason = GetWinReason(computerChoice, playerChoice);
            return $"Computer wins! {computerReason}";
        }

        private string GetWinReason(GameChoice winner, GameChoice loser)
        {
            return (winner, loser) switch
            {
                (GameChoice.Rock, GameChoice.Lizard) => "Rock crushes Lizard",
                (GameChoice.Rock, GameChoice.Scissors) => "Rock crushes Scissors",
                (GameChoice.Paper, GameChoice.Rock) => "Paper covers Rock",
                (GameChoice.Paper, GameChoice.Spock) => "Paper disproves Spock",
                (GameChoice.Scissors, GameChoice.Paper) => "Scissors cuts Paper",
                (GameChoice.Scissors, GameChoice.Lizard) => "Scissors decapitates Lizard",
                (GameChoice.Lizard, GameChoice.Spock) => "Lizard poisons Spock",
                (GameChoice.Lizard, GameChoice.Paper) => "Lizard eats Paper",
                (GameChoice.Spock, GameChoice.Scissors) => "Spock smashes Scissors",
                (GameChoice.Spock, GameChoice.Rock) => "Spock vaporizes Rock",
                _ => ""
            };
        }

        private void UpdateScore(GameResult result)
        {
            switch (result)
            {
                case GameResult.PlayerWins:
                    GameState.PlayerScore++;
                    break;
                case GameResult.ComputerWins:
                    GameState.ComputerScore++;
                    break;
            }
        }
    }
}