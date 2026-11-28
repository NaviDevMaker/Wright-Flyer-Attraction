public static class LayerUtiliys
{
    public static class NameToLayer
    {
        public const int Default = 0;
        public const int TransparentFX = 1;
        public const int IgnoreRaycast = 2;
        public const int Player = 3;
        public const int Water = 4;
        public const int UI = 5;
        public const int Ground = 6;
        public const int XRSimulation = 31;
    }

    public static class GetMask
    {
        public const int Default = 1 << 0;
        public const int TransparentFX = 1 << 1;
        public const int IgnoreRaycast = 1 << 2;
        public const int Player = 1 << 3;
        public const int Water = 1 << 4;
        public const int UI = 1 << 5;
        public const int Ground = 1 << 6;
        public const int XRSimulation = 1 << 31;
    }
}
