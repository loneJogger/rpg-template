# rpg-template

RPG game engine built in C# with MonoGame.

## Prerequisites

- [.NET 9 SDK](https://dot.net)

## Setup

Install the MonoGame project templates:

```bash
dotnet new install MonoGame.Templates.CSharp
```

Restore tools and dependencies (required after cloning):

```bash
dotnet tool restore --tool-manifest src/RpgEngine/.config/dotnet-tools.json
dotnet restore src/RpgEngine
```

## Run

```bash
dotnet run --project src/RpgEngine
```

## Project structure

```
src/RpgEngine/
  Core/         # Game loop, screen manager, base interfaces
  Screens/      # Title screen, world screen, etc.
  Entities/     # Entity → Character → Player / NPC
  Components/   # Stats, Inventory
  Items/        # Item base class, shops
  World/        # Map, tiles, terrain, collision
  UI/           # UIElement base, menus, dialog boxes
  Audio/        # AudioManager
  Content/      # Game assets (sprites, music, maps)
```
