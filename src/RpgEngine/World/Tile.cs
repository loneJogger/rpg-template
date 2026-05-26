using Microsoft.Xna.Framework;
using RpgEngine.Core;

namespace RpgEngine.World;

/// <summary>
/// A single tile in a map grid. Stores its ID, walkability, and collision bounds.
/// Tiled map data will populate these when maps are loaded.
/// </summary>
public class Tile : ICollidable
{
    /// <summary>ID referencing the tile's entry in its tileset.</summary>
    public int TileId { get; set; }

    public bool IsWalkable { get; set; }

    /// <summary>World-space bounding box used for collision detection.</summary>
    public Rectangle Bounds { get; set; }
}
