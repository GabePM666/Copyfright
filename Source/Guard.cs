using System;
using Microsoft.Xna.Framework;

namespace Copyfright
{
    public class Guard
    {
        public Vector2 Position;
        public float Direction { get; private set; }

        public float CenterX => Position.X + Tuning.GuardWidth / 2f;

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Tuning.GuardWidth, Tuning.GuardHeight);

        public Guard(Vector2 start)
        {
            Position = start;
            Direction = 1f;
        }

        public void Update(float dt)
        {
            Move(dt, Direction * Tuning.PatrolSpeed);
        }

        public void Update(float dt, float playerCenterX)
        {
            Move(dt, ChooseSpeedX(playerCenterX));
        }

        private float ChooseSpeedX(float playerCenterX)
        {
            float offset = playerCenterX - CenterX;
            float distance = Math.Abs(offset);
            if (distance >= Tuning.SightRange) return Direction * Tuning.PatrolSpeed;
            if (distance < Tuning.ArriveDistance) return 0f;
            return Math.Sign(offset) * Tuning.ChaseSpeed;
        }

        private void Move(float dt, float speedX)
        {
            if (speedX != 0f)
                Direction = Math.Sign(speedX);

            Position.X += speedX * dt;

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
