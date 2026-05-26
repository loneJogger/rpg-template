using Microsoft.Xna.Framework;
using RpgEngine.Core;

namespace RpgEngine.World;

public class Tile : ICollidable
{
    public int TileId { get; set; }
    public bool IsWalkable { get; set; }
    public Rectangle Bounds { get; set; }
}
