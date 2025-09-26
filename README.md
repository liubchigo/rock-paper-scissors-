# Rock-Paper-Scissors-Lizard-Spock Game

A modern implementation of the classic Rock-Paper-Scissors game extended with Lizard and Spock, built with C# and .NET 8. Available as both a console application and a beautiful web interface using Blazor Server.

## Features

- **🎮 Two Game Modes**: Console and Web UI versions
- **🌐 Modern Web Interface**: Interactive Blazor Server application with animations
- **📊 Score Tracking**: Keeps track of wins for both player and computer
- **📜 Game History**: View your last 10 rounds (web version)
- **✅ Input Validation**: Handles invalid input gracefully
- **🎯 Extended Rules**: Classic Rock-Paper-Scissors plus Lizard and Spock
- **📱 Responsive Design**: Web version works on desktop, tablet, and mobile
- **🎨 Beautiful UI**: Gradient backgrounds, animations, and visual feedback

## Game Rules

The game follows the extended Rock-Paper-Scissors-Lizard-Spock rules as popularized by "The Big Bang Theory":

![Rock-Paper-Scissors-Lizard-Spock Rules](docs/rpsls-rules-diagram.svg)

### How It Works:
- **🗿 Rock** crushes **🦎 Lizard** and crushes **✂️ Scissors**
- **📄 Paper** covers **🗿 Rock** and disproves **🖖 Spock**
- **✂️ Scissors** cuts **📄 Paper** and decapitates **🦎 Lizard**
- **🦎 Lizard** poisons **🖖 Spock** and eats **📄 Paper**
- **🖖 Spock** smashes **✂️ Scissors** and vaporizes **🗿 Rock**

Each choice beats exactly 2 others and loses to 2 others, making the game perfectly balanced!

## How to Play

### 🌐 Web Version (Recommended)
1. Run the web application: `dotnet run --project RockPaperScissors.csproj`
2. Open your browser to `http://localhost:5000`
3. Click on any of the 5 choice buttons (Rock, Paper, Scissors, Lizard, Spock)
4. Watch the animated results and score updates
5. View your game history and continue playing
6. Click "New Game" to reset scores

### 💻 Console Version
1. Run the console game (legacy mode)
2. Enter your choice: `rock`, `paper`, `scissors`, `lizard`, or `spock`
3. See the computer's choice and round result
4. Continue playing multiple rounds
5. Type `exit` to quit and see final scores

## Requirements

- .NET 8 SDK
- Web browser (for web version)
- VS Code (optional)

## Running the Game

### 🚀 Web Application (Primary)
```bash
dotnet run --project RockPaperScissors.csproj
```
Then open `http://localhost:5000` in your browser.

### Using VS Code Task
1. Open the project in VS Code
2. Use Ctrl/Cmd+Shift+P and run "Tasks: Run Task"
3. Select "Run Rock-Paper-Scissors Game"

### Building the Project
```bash
dotnet build RockPaperScissors.csproj
```

## Project Structure

```
rock-paper-scissors/
├── Components/                # Blazor components
│   ├── Layout/               # Layout components
│   └── Pages/                # Page components
├── Pages/                    # Razor pages
├── Services/                 # Game logic services
├── wwwroot/                  # Static web assets
│   └── css/                  # Stylesheets
├── docs/                     # Documentation assets
├── Program.cs                # Application entry point
├── RockPaperScissors.csproj # Project file
├── .github/
│   └── copilot-instructions.md
├── .vscode/
│   └── tasks.json           # VS Code tasks
└── README.md                # This file
```

## Technology Stack

- **Backend**: C# .NET 8, Blazor Server
- **Frontend**: Blazor components, HTML5, CSS3
- **Styling**: Custom CSS with gradients and animations
- **Architecture**: Clean architecture with service layer
- **Deployment**: Self-contained web application

## Implementation Details

- **🏗️ Clean Architecture**: Separation of game logic, UI, and services
- **🎨 Modern UI**: CSS gradients, animations, and responsive design
- **⚡ Real-time Updates**: Blazor Server for interactive experience
- **🔧 Type Safety**: C# enums for game choices and results
- **📐 SOLID Principles**: Dependency injection and interface-based design
- **🎯 Pattern Matching**: Modern C# features for game logic
- **🛡️ Error Handling**: Robust input validation and error management

## Features Showcase

### Web Interface
- 🎮 Interactive choice buttons with hover effects
- 🎯 Real-time score tracking
- 📊 Visual game history (last 10 rounds)
- 🎨 Beautiful gradient backgrounds
- ✨ Smooth animations and transitions
- 📱 Responsive design for all devices
- 🎲 Random computer choices with visual feedback

### Console Interface (Legacy)
- 💻 Text-based gameplay
- 📝 Command-line input validation
- 📈 Score tracking
- 🚪 Clean exit with final scores