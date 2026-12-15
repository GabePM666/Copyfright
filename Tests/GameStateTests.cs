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
    }
}
