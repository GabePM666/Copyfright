using Microsoft.Xna.Framework;
using Xunit;

namespace Copyfright.Tests
{
    public class PlayerTests
    {
        [Fact]
        public void Jump_Peaks_Around_96_Pixels()
        {
            float startY = Tuning.FloorY - Tuning.PlayerHeight;
            var player = new Player(new Vector2(Tuning.PlayerStartX, startY));
            float minY = startY;

            for (int frame = 0; frame < Tuning.JumpTestFrames; frame++)
            {
                player.Update(Tuning.SimulationStep, 0f, frame == 0);
                if (player.Position.Y < minY)
                    minY = player.Position.Y;
            }

            float peak = startY - minY;
            Assert.InRange(peak, Tuning.JumpPeakHeight - Tuning.JumpPeakTolerance, Tuning.JumpPeakHeight + Tuning.JumpPeakTolerance);
            Assert.True(player.IsOnGround);
        }
    }
}
