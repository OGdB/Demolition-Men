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
        /// <summary>A block down to this share of its health, whose loss alone would bring down
        /// <see cref="GroanCells"/> cells or more, is no longer enough support: what it holds creaks and
        /// leans, and it gives way by itself after <see cref="GroanSeconds"/>. Time to get out.</summary>
        // A hair over half: exactly half still counts after online play's rounding.
        public const float GroanHealth = 0.51f;
        public const float GroanSeconds = 1f;
        /// <summary>Holding fewer cells than this it just breaks when it's hit: a few bricks have nothing to creak.</summary>
        public const int GroanCells = 6;
    }
}
