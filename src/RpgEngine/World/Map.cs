using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.World;

/// <summary>
/// A grid of Tiles representing one map area. Handles tile access, walkability queries,
/// and coordinate conversion between world-space pixels and tile-space grid positions.
/// Rendering is not yet implemented — that will be handled via MonoGame.Extended's Tiled loader.
/// </summary>
public class Map
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Width of the map in tiles.</summary>
    public int Width { get; private set; }

    /// <summary>Height of the map in tiles.</summary>
    public int Height { get; private set; }

    /// <summary>Size of each tile in pixels.</summary>
    public int TileSize { get; private set; }

    private readonly Tile[,] _tiles;

    public Map(int width, int height, int tileSize)
    {
        Width = width;
        Height = height;
        TileSize = tileSize;
        _tiles = new Tile[width, height];
    }

    /// <summary>Returns the tile at the given grid coordinates, or null if out of bounds.</summary>
    public Tile? GetTile(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height) return null;
        return _tiles[x, y];
    }

    public void SetTile(int x, int y, Tile tile) => _tiles[x, y] = tile;

    /// <summary>Returns true if the tile at the given grid coordinates allows movement.</summary>
    public bool IsWalkable(int x, int y) => GetTile(x, y)?.IsWalkable ?? false;

    /// <summary>Converts a tile grid position to a world-space pixel position.</summary>
    public Vector2 TileToWorld(int x, int y) => new(x * TileSize, y * TileSize);

    /// <summary>Converts a world-space pixel position to a tile grid position.</summary>
    public Point WorldToTile(Vector2 worldPos) => new((int)(worldPos.X / TileSize), (int)(worldPos.Y / TileSize));

    public virtual void Update(GameTime gameTime) { }
    public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch) { }
}
