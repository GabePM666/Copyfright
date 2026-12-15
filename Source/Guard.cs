using Microsoft.Xna.Framework;

namespace Copyfright
{
    public class Guard
    {
        public Vector2 Position;
        public float Direction { get; private set; }

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Tuning.GuardWidth, Tuning.GuardHeight);

        public Guard(Vector2 start)
        {
            Position = start;
            Direction = 1f;
        }

        public void Update(float dt)
        {
            Position.X += Direction * Tuning.PatrolSpeed * dt;

            float maxLeft = Tuning.GuardMaxX - Tuning.GuardWidth;
            if (Position.X >= maxLeft)
            {
                Position.X = maxLeft;
                Direction = -1f;
            }
            else if (Position.X <= Tuning.GuardMinX)
            {
                Position.X = Tuning.GuardMinX;
                Direction = 1f;
            }
        }
    }
}
