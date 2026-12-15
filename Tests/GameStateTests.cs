using Microsoft.Xna.Framework;
using Xunit;

namespace Copyfright.Tests
{
    public class GameStateTests
    {
        [Fact]
        public void Restart_Resets_Player_Position()
        {
            var start = new Vector2(Tuning.PlayerStartX, Tuning.FloorY - Tuning.PlayerHeight);
            var state = new GameState();

            for (int frame = 0; frame < Tuning.RestartTestFrames; frame++)
                state.Update(Tuning.SimulationStep, 1f, false, false);

            Assert.NotEqual(start, state.Player.Position);
            Assert.Equal(GameStatus.Playing, state.Status);

            state.Update(Tuning.SimulationStep, 0f, false, true);

            Assert.Equal(start, state.Player.Position);
            Assert.Equal(GameStatus.Playing, state.Status);
        }

        [Fact]
        public void Touching_Cop_Removes_One_Life()
        {
            var state = new GameState();
            Assert.Equal(Tuning.MaxHealth, state.Lives);

            state.Player.Position = state.Guard.Position;
            state.Update(Tuning.SimulationStep, 0f, false, false);

            Assert.Equal(Tuning.LivesAfterOneHit, state.Lives);
            Assert.Equal(GameStatus.Playing, state.Status);
        }

        [Fact]
        public void No_Second_Hit_While_Invulnerable()
        {
            var state = new GameState();
            state.Player.Position = state.Guard.Position;

            for (int frame = 1; frame <= Tuning.HealthTestLateFrames; frame++)
            {
                state.Update(Tuning.SimulationStep, 0f, false, false);

                if (frame == Tuning.HealthTestEarlyFrames)
                    Assert.Equal(Tuning.LivesAfterOneHit, state.Lives);
            }

            Assert.Equal(Tuning.LivesAfterOneHit - 1, state.Lives);
            Assert.Equal(GameStatus.Playing, state.Status);
        }
    }
}
