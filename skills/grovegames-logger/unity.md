## Unity

- Game code does not call `Debug.Log`, because it allocates. `Debug.LogWarning` and `Debug.LogError` are allowed.
- A file that imports `UnityEngine` aliases the logger: `using ILogger = GroveGames.Logger.ILogger;`.
- Register with `builder.AddLogger()`: it takes the minimum level and console output from the settings. When they differ per build profile, add an override to that profile under Project Settings > GroveGames > Logger > Build Profile Overrides; builds made with the profile, and the editor while it is active, then use the override without any code. `builder.AddLogger(level, isConsoleEnabled)` decides in code instead; the package never decides the environment.
