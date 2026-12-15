using Xunit;

namespace Copyfright.Tests
{
    public class TuningTests
    {
        [Fact]
        public void Floor_Is_Inside_The_Window()
        {
            Assert.InRange(Tuning.FloorY, 100f, Tuning.WindowHeight - 100f);
        }
    }
}
