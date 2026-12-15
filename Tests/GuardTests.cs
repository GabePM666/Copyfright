using System;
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

        [Fact]
        public void Chases_When_Player_In_Sight()
        {
            var guard = new Guard(new Vector2(Tuning.GuardMinX, Tuning.FloorY - Tuning.GuardHeight));
            float startX = guard.Position.X;
            float playerCenterX = guard.CenterX + Tuning.SightTestInside;
            float previousX = guard.Position.X;

            for (int frame = 1; frame <= Tuning.GuardSenseTestFrames; frame++)
            {
                previousX = guard.Position.X;
                guard.Update(Tuning.SimulationStep, playerCenterX);

                if (frame == Tuning.ChaseTestCheckFrame)
                    Assert.InRange(guard.Position.X - startX, Tuning.ChaseTestTravel - Tuning.GuardTravelTolerance, Tuning.ChaseTestTravel + Tuning.GuardTravelTolerance);
            }

            Assert.True(Math.Abs(playerCenterX - guard.CenterX) < Tuning.ArriveDistance);
            Assert.Equal(previousX, guard.Position.X);
        }

        [Fact]
        public void Patrols_When_Player_Out_Of_Sight()
        {
            var guard = new Guard(new Vector2(Tuning.GuardMinX, Tuning.FloorY - Tuning.GuardHeight));
            float startX = guard.Position.X;
            float playerCenterX = guard.CenterX - Tuning.SightTestOutside;

            for (int frame = 0; frame < Tuning.GuardSenseTestFrames; frame++)
            {
                float previousX = guard.Position.X;
                guard.Update(Tuning.SimulationStep, playerCenterX);
                Assert.True(guard.Position.X > previousX);
            }

            Assert.InRange(guard.Position.X - startX, Tuning.PatrolTestTravel - Tuning.GuardTravelTolerance, Tuning.PatrolTestTravel + Tuning.GuardTravelTolerance);
        }
    }
}
