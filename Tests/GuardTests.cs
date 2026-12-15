using Microsoft.Xna.Framework;
using Xunit;

namespace Copyfright.Tests
{
    public class GuardTests
    {
        [Fact]
        public void Patrol_Stays_Between_Limits()
        {
            float floorTop = Tuning.FloorY - Tuning.GuardHeight;
            float maxLeft = Tuning.GuardMaxX - Tuning.GuardWidth;
            var guard = new Guard(new Vector2(Tuning.GuardMinX, floorTop));
            float lastDirection = guard.Direction;
            int turns = 0;

            for (int frame = 0; frame < Tuning.GuardTestFrames; frame++)
            {
                guard.Update(Tuning.SimulationStep);

                Assert.InRange(guard.Position.X, Tuning.GuardMinX, maxLeft);
                Assert.Equal(floorTop, guard.Position.Y);

                if (guard.Direction != lastDirection)
                {
                    turns++;
                    lastDirection = guard.Direction;
                }
            }

            Assert.True(turns > 0);
        }
    }
}
