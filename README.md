# Sudoku.Teacher

A Windows app that solves Sudokus step by step, and explains the tactic used in each step.

![The app has found the tactic Single coloring, and shows what it is based on](docs/screenshot.jpg)

## Features

- Applies 19 tactics, from the simplest to the most advanced, and first highlights what a tactic is based on before applying it.
- Goes back step by step, or all the way to the start.
- Opens and saves Sudokus as `.sud` files (see `src/Sudoku.Teacher/Data` for examples), or lets you enter your own.
- Click a field to enlarge it, and click a candidate to solve the field with it.
- Or use the keyboard: The arrow keys move between the fields, a number solves the field, and Tab moves on to the buttons.
- Click the name of a tactic to read about it, with an example.
- Shows how difficult a Sudoku is, and which tactics make it so.
- Checks whether a Sudoku has exactly one solution.
- Ctrl+Enter finds and applies the next tactic, and Ctrl+Z goes a step back. Ctrl+N enters a new Sudoku, Ctrl+L opens one, and Ctrl+S saves it.
- Follows the light or dark theme of Windows.

## Technology

- .NET 10 and C# 14
- WinUI 3 (Windows App SDK 2)
- MVVM Toolkit
- MSTest 4

## Build and run

Requires Windows 10 version 1809 or later, and either:

- Visual Studio 2026 with the *WinUI application development* workload: Open `src/Sudoku.Teacher.slnx`, choose the platform of your computer (e.g. x64) and run `Sudoku.Teacher`.
- The .NET 10 SDK:

```
dotnet build src/Sudoku.Teacher.slnx -p:Platform=x64
```

## Test

The model and the engine that solves the Sudokus are in `Sudoku.Teacher.Core`, which does not depend on Windows, so its tests run everywhere:

```
dotnet test src/Sudoku.Teacher.Core.Test
```

The tests of the app itself require Windows:

```
dotnet test src/Sudoku.Teacher.Test -p:Platform=x64
```

`Sudoku.Teacher.UITest` tests the running app with the mouse and keyboard, so leave them alone while it runs. It needs to know where the app is:

```
dotnet build src/Sudoku.Teacher -p:Platform=x64 -r win-x64 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true --self-contained -o app
$env:SUDOKU_TEACHER_APP = "$PWD/app/Sudoku.Teacher.exe"
dotnet test src/Sudoku.Teacher.UITest
```

All tests are also run by GitHub Actions on every push, where the user interface is tested both with and without installing the app. The screenshots taken by the tests are saved with each run.
