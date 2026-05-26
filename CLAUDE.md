# Claude instructions for rpg-template

## Code style

All C# classes and public members must have `///` XML doc comments. Keep them brief — one line is usually enough. These comments appear in VS Code hover tooltips via C# Dev Kit, so they should be useful at a glance.

```csharp
/// <summary>Manages a stack of GameScreens. Only the top screen receives Update and Draw calls.</summary>
public class ScreenManager { ... }

/// <summary>Returns true only on the frame the key was first pressed.</summary>
public bool WasJustPressed(Keys key) => ...
```
