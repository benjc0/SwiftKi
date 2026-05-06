# SwiftKi - CLI Typing Game

A simple command-line typing speed and accuracy game built in C#.

## Description

SwiftKi is a console-based typing test application that challenges users to type provided text as quickly and accurately as possible. It tracks errors and provides real-time feedback during typing.

## Features

- Random text selection from a curated set of passages
- Real-time character-by-character input feedback
- Error counting and tracking
- Completion detection with congratulations message
- Simple CLI interface

## Requirements

- .NET 10.0 SDK or later
- Windows (or compatible console environment)

## Installation

1. Clone or download the project files
2. Navigate to the project directory

## Building and Running

### Build the project:
```bash
dotnet build
```

### Run the application:
```bash
dotnet run
```

Or directly run the executable after building:
```bash
./bin/Debug/net10.0/SwiftKi.exe
```

## How to Play

1. Run the application
2. Read the displayed text
3. Type the text character by character
4. Correct characters appear as you type them
5. Incorrect characters are marked with ✗ and counted as errors
6. Complete the entire text to see your error count

## Project Structure

- `Program.cs` - Main entry point
- `TypingSession.cs` - Core typing session logic
- `TextProvider.cs` - Random text generation
- `SwiftKi.csproj` - Project configuration

## License

This project is open source. Feel free to modify and distribute.