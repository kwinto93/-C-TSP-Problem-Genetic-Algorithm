# -C-TSP-Problem-Genetic-Algorithm
Application solving TSP (Travelling salesman problem) problem using genetic algorithm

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
