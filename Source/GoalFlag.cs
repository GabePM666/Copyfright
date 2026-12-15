using Microsoft.Xna.Framework;

namespace Copyfright
{
    public class GoalFlag
    {
        public Rectangle Bounds { get; } = new Rectangle((int)Tuning.DoorX, (int)Tuning.FloorY - Tuning.DoorHeight, Tuning.DoorWidth, Tuning.DoorHeight);
    }
}
