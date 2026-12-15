namespace Copyfright
{
    public static class Tuning
    {
        public const int WindowWidth = 1280;
        public const int WindowHeight = 720;
        public const float FloorY = 440f;

        public const float MoveSpeed = 220f;
        public const float Gravity = 1800f;
        public const float JumpSpeed = 588f;
        public const int PlayerWidth = 32;
        public const int PlayerHeight = 48;
        public const float PlayerStartX = 100f;

        public const float JumpPeakHeight = 96f;
        public const float JumpPeakTolerance = 2f;
        public const float SimulationStep = 1f / 60f;
        public const int JumpTestFrames = 90;

        public const float PatrolSpeed = 60f;
        public const int GuardWidth = 32;
        public const int GuardHeight = 48;
        public const float GuardMinX = 600f;
        public const float GuardMaxX = 900f;
        public const int GuardTestFrames = 600;
    }
}
