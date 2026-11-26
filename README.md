# -C-TSP-Problem-Genetic-Algorithm
Application solving TSP (Travelling salesman problem) problem using hybrid aproach - genetic algorithm and nearest neighbours.

![alt tag](https://cloud.githubusercontent.com/assets/4293290/7105540/0e66c408-e11f-11e4-9d85-7bdef2c24367.PNG)

Features:
- simple GUI, providing access to the most important algorithm variables
- step by step visualization of the map with current routes
- you can export the map of the solution to the *.png
- you can load the test data from http://www.math.uwaterloo.ca/tsp/data/
- English language
- runs on Windows, macOS and Linux ([Avalonia UI](https://avaloniaui.net/), .NET 10)

Project structure:
- `Tsp/Tsp.Core` – UI-free library: models, genetic algorithm, hill climbing, TSPLIB loading, CSV log
- `Tsp/Tsp` – Avalonia desktop application

Build & run (requires the [.NET 10 SDK](https://dotnet.microsoft.com/download)):
```
dotnet run --project Tsp/Tsp
```

Self-contained build for macOS (Apple Silicon; use `osx-x64` for Intel Macs):
```
dotnet publish Tsp/Tsp -c Release -r osx-arm64 --self-contained
```

## AI-assisted work

The original application (2015, university workshop, .NET Framework 4.5 / WPF) was written by hand: everything up to commit `7a0cbc3`.

In November 2026, the following changes were made with AI ([Claude Code](https://claude.com/claude-code), model Claude Opus 5.5) at the author's request. These commits carry a `Co-Authored-By: Claude` trailer:
- `9b0a1ff` – migration to .NET 10 + Avalonia 12 for macOS/Linux support: split into `Tsp.Core` and `Tsp`, SDK-style projects, WPF windows ported to Avalonia (file dialogs, PNG export, message box), build instructions
- `f841efa` – UI stays responsive while an algorithm runs, map preview scaled to fit the window
- `3462d74` – map drawn with north at the top (TSP files list latitude before longitude)
- this section

The algorithm code (models, genetic algorithm, hill climbing, TSP file loading, CSV log) was moved to `Tsp.Core` unchanged. Known bugs were intentionally left for the author to fix. Commits without the trailer are the author's own work.
