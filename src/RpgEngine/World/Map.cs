using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RpgEngine.World;

public class Map
{
    public string Name { get; set; } = string.Empty;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int TileSize { get; private set; }

    private readonly Tile[,] _tiles;

    public Map(int width, int height, int tileSize)
    {
        Width = width;
        Height = height;
        TileSize = tileSize;
        _tiles = new Tile[width, height];
    }

    public Tile? GetTile(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height) return null;
        return _tiles[x, y];
    }

    public void SetTile(int x, int y, Tile tile) => _tiles[x, y] = tile;

    public bool IsWalkable(int x, int y) => GetTile(x, y)?.IsWalkable ?? false;

    public Vector2 TileToWorld(int x, int y) => new(x * TileSize, y * TileSize);
    public Point WorldToTile(Vector2 worldPos) => new((int)(worldPos.X / TileSize), (int)(worldPos.Y / TileSize));

    public virtual void Update(GameTime gameTime) { }
    public virtual void Draw(GameTime gameTime, SpriteBatch spriteBatch) { }
}
