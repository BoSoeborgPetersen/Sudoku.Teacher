# Sudoku.Teacher

A free Windows app that teaches you to solve Sudokus: It finds the next step, shows what it is based on, and explains the tactic.

![The app has found the tactic Single coloring, and shows what it is based on](docs/screenshot.jpg)

## Features

- Applies 19 tactics, from the simplest to the most advanced, and first highlights what a tactic is based on before applying it.
- Goes back step by step, or all the way to the start.
- Makes new Sudokus, with the difficulty you choose on a slider.
- Lets you type your own Sudoku, e.g. from a newspaper.
- Opens and saves Sudokus as `.sud` files (see `src/Sudoku.Teacher/Data` for examples).
- Click a field to enlarge it, and click a candidate to solve the field with it.
- Or use the keyboard: The arrow keys move between the fields, a number solves the field, and Tab moves on to the buttons.
- Click the name of a tactic to read about it, with an example.
- Shows how difficult a Sudoku is, and which tactics make it so.
- Checks whether a Sudoku has exactly one solution.
- Ctrl+Enter finds and applies the next tactic, and Ctrl+Z goes a step back. Ctrl+N makes a new Sudoku, Ctrl+T lets you type one, Ctrl+L opens one, and Ctrl+S saves it.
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

## Publish

`.github/package-app.ps1` builds the package for the Microsoft Store, which is also saved with each run of GitHub Actions. [docs/store](docs/store/README.md) describes how to publish it, and has the texts for the store.

## Credits

- The modern Sudoku is believed to be made by Howard Garns in 1979, under the name *Number Place*. The Japanese publisher Nikoli gave it the name *Sudoku*.
- The tactics, and names like *X-wing* and *Swordfish*, come from Sudoku players all over the world.
- The Sudokus and the examples in the app are made by its own generator.

## License and privacy

The source code can be used by everyone under the [MIT license](LICENSE). The libraries that the app is distributed with have [their own licenses](src/Sudoku.Teacher/Licenses/ThirdPartyNotices.txt).

The app does not collect any information about you, see [Privacy](PRIVACY.md).
