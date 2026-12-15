namespace Copyfright
{
    public static class Tuning
    {
        public const int WindowWidth = 1280;
        public const int WindowHeight = 720;
        public const float FloorY = 600f;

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

        public const float SightRange = 220f;
        public const float ChaseSpeed = 110f;
        public const float ArriveDistance = 12f;

        public const int GuardSenseTestFrames = 120;
        public const float SightTestInside = 215f;
        public const float SightTestOutside = 225f;
        public const int ChaseTestCheckFrame = 60;
        public const float ChaseTestTravel = 110f;
        public const float PatrolTestTravel = 120f;
        public const float GuardTravelTolerance = 2f;

        public const float DoorX = 1100f;
        public const int DoorWidth = 48;
        public const int DoorHeight = 64;
        public const float MessageX = 420f;
        public const float MessageY = 200f;

        public const int RestartTestFrames = 30;

        public const int PlayerDrawWidth = 48;
        public const int PlayerDrawHeight = 72;
        public const int GuardDrawWidth = 48;
        public const int GuardDrawHeight = 72;
        public const int DoorDrawWidth = 72;
        public const int DoorDrawHeight = 96;
        public const int HeartSize = 48;
        public const int HeartMargin = 8;

        public const int MaxHealth = 3;
        public const float InvulnerableTime = 1f;

        public const int LivesAfterOneHit = 2;
        public const int HealthTestEarlyFrames = 54;
        public const int HealthTestLateFrames = 66;

        public const string PlayerTexture = "Assets/pip";
        public const string GuardTexture = "Assets/guard";
        public const string DoorTexture = "Assets/door";
        public const string HeartTexture = "Assets/heart";
        public const string BackgroundTexture = "Assets/background";
    }
}
