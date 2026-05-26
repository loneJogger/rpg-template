using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using RpgEngine.Components;

namespace RpgEngine.Entities;

public abstract class Character : Entity
{
    public string Name { get; set; }
    public Stats Stats { get; protected set; }
    public Inventory Inventory { get; protected set; }

    protected Character(string name)
    {
        Name = name;
        Stats = new Stats();
        Inventory = new Inventory();
    }

    public override void Update(GameTime gameTime) { }
    public override void Draw(GameTime gameTime, SpriteBatch spriteBatch) { }
}
