using Microsoft.Xna.Framework;

namespace RpgEngine.Core;

public interface ICollidable
{
    Rectangle Bounds { get; }
    bool CollidesWith(ICollidable other) => Bounds.Intersects(other.Bounds);
}
