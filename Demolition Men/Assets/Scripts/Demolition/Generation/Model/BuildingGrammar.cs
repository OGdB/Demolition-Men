using System.Collections.Generic;
using UnityEngine;

namespace Demolition.Generation
{
    /// <summary>
    /// Archetype + seed → <see cref="BuildingSpec"/>. A building is a stack of storeys:
    /// two walls (windows, a door at street level), a floor slab between storeys with a
    /// stairwell gap and a ladder up it, optional interior supports, optional
    /// setback (upper storeys narrower, resting on the slab), then a roof and maybe a
    /// chimney. Everything on the ground row is an anchor.
    ///
    /// Glass carries nothing, so a wall with a window hangs from the slab above it. The
    /// supports are the backbone: stairwells never cut a slab piece off from them, and
    /// buildings without supports only get street-level windows.
    /// </summary>
    public static class BuildingGrammar
    {
        public const int MinStorey = 4;
        public const int MaxAttempts = 24;

        /// <summary>The <see cref="BuildingArchetype.shape"/> of a building with an open storey on two pillars (<see cref="Pillar"/>).</summary>
        public const string PillarShape = "pillar";

        /// <summary>Generate, then validate; retry with derived seeds until the building
        /// stands and hits the archetype's weak-point target. Same seed, same result.</summary>
        public static BuildingSpec GenerateValid(BuildingArchetype archetype, int seed, out BuildingReport report)
        {
            BuildingSpec best = null;
            report = null;
            for (int attempt = 0; attempt < MaxAttempts; attempt++)
            {
                int attemptSeed = attempt == 0 ? seed : unchecked(seed * 31 + attempt * 7919);
                BuildingSpec spec = Generate(archetype, attemptSeed);
                BuildingReport r = BuildingValidator.Validate(spec, archetype);
                r.Attempts = attempt + 1;
                if (r.MeetsTargets)
                {
                    report = r;
                    return spec;
                }
                if (best == null || (r.Supported && !report.Supported))
                {
                    best = spec;
                    report = r;
                }
            }
            return best;
        }

        public static BuildingSpec Generate(BuildingArchetype a, int seed)
        {
            if (a.High)
                return a.shape == PillarShape ? Pillar(a, seed) : throw new System.ArgumentException($"{a.id}: no shape called \"{a.shape}\"");
            var rng = new Pcg32(seed);
            var spec = new BuildingSpec(a.id, seed);

            int width = Mathf.Max(5, a.width.Pick(rng));
            int floors = Mathf.Max(1, a.floors.Pick(rng));
            int storey = Mathf.Max(MinStorey, a.floorHeight.Pick(rng));
            int fullStoreys = a.setbackFloor.max > 0 ? Mathf.Max(1, a.setbackFloor.Pick(rng)) : int.MaxValue;
            int setback = Mathf.Max(0, a.setback.Pick(rng));
            int spacing = Mathf.Max(0, a.columnSpacing.Pick(rng));
            TileKind wall = BuildingArchetype.ParseTile(a.wall, TileKind.Brick);
            TileKind floor = BuildingArchetype.ParseTile(a.floor, TileKind.Plank);
            TileKind roof = BuildingArchetype.ParseTile(a.roof, TileKind.Beam);
            bool doorLeft = rng.Chance(0.5f) && !a.Plated;
            TileKind shutter = BuildingArchetype.ParseTile(a.shutter, wall);

            int prevLeft = 0, prevRight = width - 1;
            List<int> prevSupports = SupportXs(spacing, prevLeft, prevRight);
            for (int s = 0; s < floors; s++)
            {
                int inset = s >= fullStoreys ? setback : 0;
                int left = inset, right = width - 1 - inset;
                if (right - left < 4)
                {
                    left = prevLeft; // too narrow to set back: keep the width below
                    right = prevRight;
                }

                int y0 = s * storey;
                List<int> supports = SupportXs(spacing, left, right);
                if (s > 0)
                {
                    int from = Mathf.Min(left, prevLeft), to = Mathf.Max(right, prevRight);
                    int gap = Stairwell(prevSupports, supports, from, to, left, right, s % 2 == 1);
                    Slab(spec, floor, y0, from, to, left, right, gap);
                    if (gap != int.MinValue)
                    {
                        // A ladder up the gap, fixed to the slab's edge beside it: in the gap's left
                        // cell, or its right one when the left would stand over the stairwell below
                        // (over the ladder that comes up there, when the two stairwells line up).
                        int foot = s == 1 ? 0 : y0 - storey + 1;
                        bool far = foot > 0 && spec.IsFree(gap, foot - 1)
                            && (!spec.IsFree(gap + 1, foot - 1) || spec.Ladders[spec.Ladders.Count - 1].X == gap + 1);
                        spec.Ladders.Add(new SpecLadder
                        {
                            X = far ? gap + 1 : gap, Y = foot, Top = y0 + 1, Host = new Vector2Int(far ? gap + 2 : gap - 1, y0),
                        });
                    }
                }
                bool door = s == 0 && a.door;
                float windows = s == 0 || spacing > 0 ? a.windowChance : 0f;
                // A plated front: no way in at street level, and always a window over it.
                bool front = a.Plated && s == 0;
                Wall(spec, rng, front ? shutter : wall, left, y0, storey, door && doorLeft,
                    front ? 0f : a.Plated && s == 1 ? 1f : windows, a.tallBrickChance);
                Wall(spec, rng, wall, right, y0, storey, door && !doorLeft, windows, a.tallBrickChance);
                foreach (int x in supports)
                    for (int y = s == 0 ? 0 : y0 + 1; y < y0 + storey; y++)
                        spec.TryPlace(TileKind.Support, x, y);
                prevLeft = left;
                prevRight = right;
                prevSupports = supports;
            }

            int roofY = floors * storey;
            Roof(spec, roof, wall, prevLeft, prevRight, roofY);
            if (rng.Chance(a.chimneyChance))
            {
                int x = rng.Range(prevLeft + 1, prevRight - 1);
                int height = rng.Range(1, 2);
                // The tilesets' first look is the stack, which grows; the others (a water tank, an
                // AC unit, a vent, a sign box) are things that stand on a roof once.
                int look = Look(seed, x, roofY) % 3;
                if (look != 0)
                    height = 1;
                for (int i = 0; i < height; i++)
                    spec.TryPlace(TileKind.Chimney, x, roofY + 1 + i, look);
            }
            Furnishing.Furnish(spec, a.furnish);
            return spec;
        }

        /// <summary>
        /// A building that looks like any other from the street, with an open storey over its
        /// ground floor: windows in both walls and no column but two pillars of wall, one in each half,
        /// holding up the archetype's storeys above it, whose columns stand over the pillars. Take one
        /// pillar and the other holds everything; take both (or the slab under them) and everything
        /// above comes down. The ground floor has solid walls with a door at each end and supports
        /// close together: knock anything out of it and the rest holds (no window leaves a wall
        /// hanging, no column stands alone). Nothing above the ground floor stands straight on one of
        /// its columns, so a hit at the street moves no load up there either, and nothing up there is
        /// ever overloaded: it falls only when it loses its last way down.
        /// </summary>
        private static BuildingSpec Pillar(BuildingArchetype a, int seed)
        {
            var rng = new Pcg32(seed);
            var spec = new BuildingSpec(a.id, seed);

            int width = Mathf.Max(7, a.width.Pick(rng));
            int floors = Mathf.Max(1, a.floors.Pick(rng));
            int storey = Mathf.Max(MinStorey, a.floorHeight.Pick(rng));
            int spacing = Mathf.Max(2, a.columnSpacing.Pick(rng));
            TileKind wall = BuildingArchetype.ParseTile(a.wall, TileKind.Brick);
            TileKind floor = BuildingArchetype.ParseTile(a.floor, TileKind.Plank);
            TileKind roof = BuildingArchetype.ParseTile(a.roof, TileKind.Beam);
            int left = 0, right = width - 1;
            List<int> supports = SupportXs(spacing, left, right);

            // The ground floor; its walls rise through its ceiling, as they do through every slab. A
            // door at each end: walls that shrug off hits mustn't hold up whoever only wants to get past.
            Wall(spec, rng, wall, left, 0, storey + 1, a.door, 0f, a.tallBrickChance);
            Wall(spec, rng, wall, right, 0, storey + 1, a.door, 0f, a.tallBrickChance);
            foreach (int x in supports)
                for (int y = 0; y < storey; y++)
                    spec.TryPlace(TileKind.Support, x, y);
            Slab(spec, floor, storey, left, right, left, right, int.MinValue);

            // The open storey: a window in each wall, which carries nothing, and the pillars.
            List<int> pillars = Pillars(rng, width, supports);
            Wall(spec, rng, wall, left, storey, storey, false, 1f, a.tallBrickChance);
            Wall(spec, rng, wall, right, storey, storey, false, 1f, a.tallBrickChance);
            foreach (int x in pillars)
                for (int y = storey + 1; y < 2 * storey; y++)
                    spec.TryPlace(wall, x, y, (int)(rng.Next() & 0xFF));
            foreach (int x in pillars)
                spec.Keys.Add(spec.At(new Vector2Int(x, storey + 1)));

            // The storeys above, with supports over the pillars: they carry the slabs, so the walls
            // may have windows, and no slab hangs on one column.
            int top = 2 * storey;
            for (int s = 0; s < floors; s++)
            {
                int y0 = top + s * storey;
                Slab(spec, floor, y0, left, right, left, right, int.MinValue);
                Wall(spec, rng, wall, left, y0, storey, false, a.windowChance, a.tallBrickChance);
                Wall(spec, rng, wall, right, y0, storey, false, a.windowChance, a.tallBrickChance);
                foreach (int x in pillars)
                    for (int y = y0 + 1; y < y0 + storey; y++)
                        spec.TryPlace(TileKind.Support, x, y);
            }

            int roofY = top + floors * storey;
            Roof(spec, roof, wall, left, right, roofY);
            if (rng.Chance(a.chimneyChance))
            {
                int x = rng.Range(left + 1, right - 1);
                int look = Look(seed, x, roofY) % 3;
                int height = look == 0 ? rng.Range(1, 2) : 1;
                for (int i = 0; i < height; i++)
                    spec.TryPlace(TileKind.Chimney, x, roofY + 1 + i, look);
            }
            Furnishing.Furnish(spec, a.furnish);
            return spec;
        }

        // One pillar in each half of the open storey: a column clear of the wall, and beside the
        // supports below rather than over one (over one, a street hit would move load onto it).
        private static List<int> Pillars(Pcg32 rng, int width, List<int> supports)
        {
            int half = (width - 1) / 2 - 1;
            var pillars = new List<int>(2);
            foreach ((int from, int to) in new[] { (2, half), (width - 1 - half, width - 3) })
            {
                var free = new List<int>();
                for (int x = from; x <= to; x++)
                    if (!supports.Contains(x))
                        free.Add(x);
                pillars.Add(free.Count > 0 ? free[rng.Range(0, free.Count - 1)] : from);
            }
            return pillars;
        }

        // A sprite variant for a block the random stream has no number for: one more draw
        // would change every building this grammar has ever made.
        private static int Look(int seed, int x, int y) =>
            (int)(unchecked((uint)(seed * 31 + x * 17 + y) * 2654435761u) >> 24);

        private static void Wall(BuildingSpec spec, Pcg32 rng, TileKind kind, int x, int y0, int storey, bool door,
            float windowChance, float tallBrickChance)
        {
            int top = y0 + storey - 1;
            if (door)
                spec.TryPlace(TileKind.Door, x, y0);
            else if (rng.Chance(windowChance))
            {
                // Variants in a tileset's order: a plain pane, blinds, boarded up (the rarest).
                int look = Look(spec.Seed, x, y0) % 20;
                spec.TryPlace(TileKind.Glass, x, y0 + 1, look < 10 ? 0 : look < 17 ? 1 : 2);
            }

            for (int y = y0; y <= top; y++)
            {
                if (!spec.IsFree(x, y))
                    continue;
                int variant = (int)(rng.Next() & 0xFF);
                bool tall = kind == TileKind.Brick && y < top && spec.IsFree(x, y + 1) && rng.Chance(tallBrickChance);
                spec.TryPlace(tall ? TileKind.BrickTall : kind, x, y, variant);
            }
        }

        private static List<int> SupportXs(int spacing, int left, int right)
        {
            var xs = new List<int>();
            if (spacing > 0)
                for (int x = left + spacing; x <= right - 2; x += spacing)
                    xs.Add(x);
            return xs;
        }

        // Left cell of a two-cell stairwell, or int.MinValue for none. It keeps clear of
        // the walls and of supports above and below, and both slab pieces it leaves must
        // rest on a support from the storey below. Prefers alternating sides.
        private static int Stairwell(List<int> below, List<int> above, int from, int to, int wallLeft, int wallRight, bool preferLeft)
        {
            int best = int.MinValue;
            for (int g = wallLeft + 2; g + 1 <= wallRight - 2; g++)
            {
                if (below.Contains(g) || below.Contains(g + 1) || above.Contains(g) || above.Contains(g + 1))
                    continue;
                bool leftHeld = false, rightHeld = false;
                foreach (int x in below)
                {
                    leftHeld |= x >= from && x < g;
                    rightHeld |= x > g + 1 && x <= to;
                }
                if (!leftHeld || !rightHeld)
                    continue;
                if (best == int.MinValue || !preferLeft)
                    best = g;
                if (preferLeft)
                    break;
            }
            return best;
        }

        // The slab covers both this storey and the one below (a setback leaves ledges),
        // minus this storey's walls and the stairwell.
        private static void Slab(BuildingSpec spec, TileKind kind, int y, int from, int to, int wallLeft, int wallRight, int gap)
        {
            bool Open(int x) => x >= from && x <= to && x != wallLeft && x != wallRight
                                && x != gap && x != gap + 1 && spec.IsFree(x, y);

            for (int x = from; x <= to; x++)
            {
                if (!Open(x))
                    continue;
                if (TileKinds.Size(kind).x == 2)
                {
                    if (Open(x + 1))
                    {
                        spec.TryPlace(kind, x, y);
                        x++;
                    }
                    else
                    {
                        spec.TryPlace(TileKind.Plank, x, y);
                    }
                }
                else
                {
                    spec.TryPlace(kind, x, y);
                }
            }
        }

        // Where the roof can't cover a wall's top cleanly, the wall rises through the roof row
        // instead, as it does through every slab: at both ends under a floor board (a see-through
        // kind leaves the lower half of its cell open, a gap over the wall), and at the right end
        // when two-cell pieces don't fit the width.
        private static void Roof(BuildingSpec spec, TileKind kind, TileKind wall, int left, int right, int y)
        {
            int wide = TileKinds.Size(kind).x;
            if (TileKinds.SeeThrough(kind))
            {
                spec.TryPlace(wall, left, y, Look(spec.Seed, left, y));
                left++;
                spec.TryPlace(wall, right, y, Look(spec.Seed, right, y));
                right--;
            }
            if ((right - left + 1) % wide != 0)
            {
                spec.TryPlace(wall, right, y, Look(spec.Seed, right, y));
                right--;
            }
            for (int x = left; x <= right; x += wide)
                spec.TryPlace(kind, x, y);
        }
    }
}
