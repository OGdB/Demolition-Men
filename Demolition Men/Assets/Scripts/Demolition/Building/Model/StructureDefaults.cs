namespace Demolition
{
    /// <summary>Default structural tuning, shared by <see cref="DestructibleBuilding"/> and
    /// the building validator so generated buildings are judged by the rules they'll play by.</summary>
    public static class StructureDefaults
    {
        public const int StressScanRange = 6;
        public const float ColumnLoadCapacity = 4f;
        public const float ColumnMomentCapacity = 8f;
        public const float OverloadTolerance = 0.6f;
        public const float CrumbleDamageRate = 150f;
        /// <summary>A collapse of at least <see cref="GroanCells"/> cells creaks this long before it falls:
        /// time to get out from under it. The cells count as gone from the start.</summary>
        public const float GroanSeconds = 1f;
        /// <summary>Fewer cells than this drop at once: a few loose bricks have nothing to creak.</summary>
        public const int GroanCells = 6;
    }
}
