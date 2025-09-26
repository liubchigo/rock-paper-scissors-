# Rock-Paper-Scissors Console Game

A simple console-based Rock-Paper-Scissors game built with C# and .NET 8.

## Features

- **Interactive Gameplay**: Play multiple rounds against the computer
- **Score Tracking**: Keeps track of wins for both player and computer
- **Input Validation**: Handles invalid input gracefully
- **Clean Exit**: Type "exit" to quit and see final scores
- **Random Computer Moves**: Computer makes random choices each round

## How to Play

1. Run the game using `dotnet run` or the VS Code task
2. Enter your choice: `rock`, `paper`, or `scissors`
3. See the computer's choice and round result
4. Continue playing multiple rounds
5. Type `exit` to quit and see final scores

## Game Rules

- Rock beats Scissors
- Paper beats Rock  
- Scissors beats Paper
- Same choices result in a tie

## Requirements

- .NET 8 SDK
- VS Code (optional)

## Running the Game

### Using VS Code
1. Open the project in VS Code
2. Use Ctrl/Cmd+Shift+P and run "Tasks: Run Task"
3. Select "Run Rock-Paper-Scissors Game"

### Using Terminal
```bash
dotnet run --project RockPaperScissors.csproj
```

### Building the Project
```bash
dotnet build RockPaperScissors.csproj
```

## Project Structure

```
rock-paper-scissors/
├── Program.cs                 # Main game logic
├── RockPaperScissors.csproj  # Project file
├── .github/
│   └── copilot-instructions.md
├── .vscode/
│   └── tasks.json            # VS Code tasks
└── README.md                 # This file
```

## Implementation Details

- Uses C# enums for type-safe game choices
- Implements clean separation of concerns with methods
- Follows .NET naming conventions
- Includes proper error handling for user input
- Uses pattern matching for game logic