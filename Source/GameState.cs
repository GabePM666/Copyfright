using Microsoft.Xna.Framework;

namespace Copyfright
{
    public enum GameStatus
    {
        Playing,
        Won,
        Lost
    }

    public class GameState
    {
        public Player Player { get; private set; }
        public Guard Guard { get; private set; }
        public GoalFlag Door { get; } = new GoalFlag();
        public GameStatus Status { get; private set; }
        public int Lives { get; private set; }
        public float InvulnerableTimer { get; private set; }

        public GameState()
        {
            Restart();
        }

        public void Restart()
        {
            Player = new Player(new Vector2(Tuning.PlayerStartX, Tuning.FloorY - Tuning.PlayerHeight));
            Guard = new Guard(new Vector2(Tuning.GuardMinX, Tuning.FloorY - Tuning.GuardHeight));
            Status = GameStatus.Playing;
            Lives = Tuning.MaxHealth;
            InvulnerableTimer = 0f;
        }

        public void Update(float dt, float moveInput, bool jumpHeld, bool restartHeld)
        {
            if (restartHeld)
            {
                Restart();
                return;
            }

            if (Status != GameStatus.Playing)
                return;

            Player.Update(dt, moveInput, jumpHeld);
            Guard.Update(dt, Player.Bounds.Center.X);

            if (InvulnerableTimer > 0f)
                InvulnerableTimer -= dt;

            if (Player.Bounds.Intersects(Guard.Bounds))
            {
                if (InvulnerableTimer <= 0f)
                {
                    Lives--;
                    InvulnerableTimer = Tuning.InvulnerableTime;
                    if (Lives <= 0)
                        Status = GameStatus.Lost;
                }
            }
            else if (Player.Bounds.Intersects(Door.Bounds))
                Status = GameStatus.Won;
        }
    }
}
