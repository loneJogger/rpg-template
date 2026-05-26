using Microsoft.Xna.Framework;

namespace RpgEngine.Core;

/// <summary>
/// Implemented by anything that participates in collision detection: tiles, entities, triggers.
/// </summary>
public interface ICollidable
{
    /// <summary>The axis-aligned bounding box used for collision checks.</summary>
    Rectangle Bounds { get; }

    /// <summary>Returns true if this object's bounds overlap with another collidable.</summary>
    bool CollidesWith(ICollidable other) => Bounds.Intersects(other.Bounds);
}
