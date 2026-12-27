# Publish in the Microsoft Store

The name **Sudoku Teacher** is reserved in [Partner Center](https://partner.microsoft.com/dashboard) by the publisher *Bo Søborg Petersen Apps*. `Name`, `Publisher` and `PublisherDisplayName` in `src/Sudoku.Teacher/Package.appxmanifest` have to be the same as in *Product identity* there. They are not secret.

## Publish a version

1. Raise the version in `src/Sudoku.Teacher/Package.appxmanifest`, unless it has not been published before. The last number has to be 0.
2. Push it, and download *package for the Microsoft Store* from the run of GitHub Actions.
3. Start a submission in Partner Center, upload the `.msixbundle` file, and fill in the rest with the values below.

## Values

| Field | Value |
| --- | --- |
| Price | Free |
| Category | Games, *Puzzle & trivia* |
| Does it collect personal information? | No |
| Privacy policy | <https://github.com/BoSoeborgPetersen/Sudoku.Teacher/blob/master/PRIVACY.md> |
| Website | <https://github.com/BoSoeborgPetersen/Sudoku.Teacher> |
| Support | <https://github.com/BoSoeborgPetersen/Sudoku.Teacher/issues> |
| Age rating | Answer *No* to all questions about violence, gambling, purchases, communication and sharing |
| Copyright | Copyright © 2023-2026 Bo Søborg Petersen |
| License | <https://github.com/BoSoeborgPetersen/Sudoku.Teacher/blob/master/LICENSE> |
| App tile icon (300 x 300) | [icon-300.png](icon-300.png) |
| Box art (1080 x 1080) | [logo-1080.png](logo-1080.png) |
| Poster art (1440 x 2160) | [poster-1440.png](poster-1440.png) |
| Screenshots | The pictures named `screenshot` in this folder |

**Why is `runFullTrust` needed?**

> It is a desktop app made with WinUI 3 and the Windows App SDK, which has to run with full trust. It only reads and writes the Sudoku files that the user chooses in the file dialogs.

**Short description**

> Learn to solve Sudokus. The app finds the next step, shows what it is based on, and explains the tactic.

**Description**

> Stuck in a Sudoku? Sudoku Teacher does not just give you the answer. It shows you the next step, marks the fields and numbers it is based on, and explains the tactic behind it, so you can find it yourself the next time.
>
> Let the app make a new Sudoku, and choose how difficult it should be, or type the one you are stuck in. Solve it yourself, and ask for help when you need it.
>
> The app knows 19 tactics, from the simplest to advanced ones like X-wing, Swordfish and coloring. Each of them has a description with an example.
>
> It is free, without ads, and does not collect any information about you.

**Features**

- Finds the next step, and shows what it is based on
- Explains 19 tactics, with an example of each
- Makes new Sudokus, from very easy to almost unsolvable
- Lets you type your own Sudoku
- Shows how difficult a Sudoku is, and which tactics it takes
- Goes back step by step
- Can be used with only the keyboard
- Follows the light or dark theme of Windows

**Search terms**

> sudoku, sudoku solver, learn sudoku, sudoku tactics, puzzle, x-wing, brain training
