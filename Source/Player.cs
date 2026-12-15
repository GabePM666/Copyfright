using Microsoft.Xna.Framework;

namespace Copyfright
{
    public class Player
    {
        private bool wasJumpHeld;

        public Vector2 Position;
        public Vector2 Velocity;
        public bool IsOnGround { get; private set; }

        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Tuning.PlayerWidth, Tuning.PlayerHeight);

        public Player(Vector2 start)
        {
            Position = start;
            Velocity = Vector2.Zero;
            IsOnGround = true;
        }

        public void Update(float dt, float moveInput, bool jumpHeld)
        {
            Velocity.X = moveInput * Tuning.MoveSpeed;

            bool jumpPressed = jumpHeld && !wasJumpHeld;
            wasJumpHeld = jumpHeld;

            if (jumpPressed && IsOnGround)
            {
                Velocity.Y = -Tuning.JumpSpeed;
                IsOnGround = false;
            }

            Position.X += Velocity.X * dt;
            Position.Y += Velocity.Y * dt + 0.5f * Tuning.Gravity * dt * dt;
            Velocity.Y += Tuning.Gravity * dt;

            float groundTop = Tuning.FloorY - Tuning.PlayerHeight;
            if (Position.Y >= groundTop)
            {
                Position.Y = groundTop;
                Velocity.Y = 0f;
                IsOnGround = true;
            }
            else
            {
                IsOnGround = false;
            }
        }
    }
}
