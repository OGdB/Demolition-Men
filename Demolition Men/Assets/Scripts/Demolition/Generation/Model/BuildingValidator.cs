using System.Collections.Generic;
using Demolition.Core;
using UnityEngine;

namespace Demolition.Generation
{
    public sealed class BuildingReport
    {
        public int Cells;
        /// <summary>Cells with no path to the ground at spawn (must be 0).</summary>
        public int UnsupportedCells;
        /// <summary>Blocks whose loss brings down at least the archetype's cascade share: at ground level,
        /// or above it for a <see cref="BuildingArchetype.High"/> archetype.</summary>
        public readonly List<SpecBlock> WeakPoints = new List<SpecBlock>();
        /// <summary>Ground-level blocks that would be weak points of a <see cref="BuildingArchetype.High"/>
        /// archetype, which must have none.</summary>
        public int StreetWeakPoints;
        /// <summary>Largest share of the building one block of those was seen to bring down.</summary>
        public float MaxCascade;
        /// <summary>Share of a high building brought down by losing all its <see cref="BuildingSpec.Keys"/>,
        /// which must be at least the archetype's cascade share; 0 for any other.</summary>
        public float KeysCascade;
        public bool MeetsTargets;
        public int Attempts = 1;

        public bool Supported => UnsupportedCells == 0;

        public override string ToString() =>
            $"cells {Cells}, unsupported {UnsupportedCells}, weak points {WeakPoints.Count}, street weak points {StreetWeakPoints}, " +
            $"max cascade {MaxCascade:P0}, keys {KeysCascade:P0}, attempts {Attempts}, {(MeetsTargets ? "OK" : "FAIL")}";
    }

    /// <summary>
    /// Judges a spec with the rules it will play by: the same support graph, stress
    /// heuristic and overload crumble as <see cref="DestructibleBuilding"/>. A weak point
    /// is a ground-level block whose destruction (plus everything that then detaches
    /// or crumbles) takes down a big share of the building — the "hit it there" spot
    /// that makes demolition feel smart. A <see cref="BuildingArchetype.High"/> archetype turns that
    /// round: no block at the street is one, and up high it stands on its <see cref="BuildingSpec.Keys"/>,
    /// which bring it down together, each with the others gone (its archetype may want no weak point).
    /// </summary>
    public static class BuildingValidator
    {
        /// <summary>A crumble only counts toward a weak point if it happens this soon after
        /// the previous loss; slower creaking isn't a collapse the player will notice.</summary>
        public const float CrumbleWindowSeconds = 3f;

        public static BuildingReport Validate(BuildingSpec spec, BuildingArchetype archetype)
        {
            var report = new BuildingReport { Cells = spec.CellCount };
            BuildingStructure structure = spec.ToStructure();
            report.UnsupportedCells = spec.CellCount - structure.ComputeSupported().Count;
            if (!report.Supported)
                return report;

            Dictionary<Vector2Int, CellStress> baseline = Stress(structure);
            foreach (SpecBlock block in spec.Blocks)
            {
                if (block.Material == BlockMaterial.Glass || (!archetype.High && !AtStreet(block)))
                    continue;
                float lost = Cascade(spec, baseline, block, archetype.weakPointCascade);
                report.MaxCascade = Mathf.Max(report.MaxCascade, lost);
                if (lost < archetype.weakPointCascade)
                    continue;
                if (archetype.High && AtStreet(block))
                    report.StreetWeakPoints++;
                else
                    report.WeakPoints.Add(block);
            }
            if (spec.High)
                report.KeysCascade = Cascade(spec, baseline, spec.Keys);
            report.MeetsTargets = report.StreetWeakPoints == 0 && archetype.weakPoints.Contains(report.WeakPoints.Count)
                && (!archetype.High || report.KeysCascade >= archetype.weakPointCascade);
            return report;
        }

        /// <summary>In the bottom two rows: what a player in the street hits.</summary>
        public static bool AtStreet(SpecBlock block) => block.Rect.yMin <= 1;

        /// <summary>
        /// The ground-level block whose loss brings down the most of the building, replayed the
        /// way <see cref="Validate"/> judges weak points (detach, then overload crumble); for a
        /// <see cref="BuildingSpec.High"/> building the first of its keys, with what losing all of them
        /// brings down. A Clip Lab shot hits it, and a level's first buildings carry their painted X
        /// on it (<c>LevelLayout.WeakMark</c>). Null when nothing there can be hit (no blocks, only glass).
        /// </summary>
        public static SpecBlock WeakPoint(BuildingSpec spec, out float cascade)
        {
            cascade = 0f;
            SpecBlock best = null;
            Dictionary<Vector2Int, CellStress> baseline = Stress(spec.ToStructure());
            if (spec.High)
            {
                cascade = Cascade(spec, baseline, spec.Keys);
                return spec.Keys[0];
            }
            foreach (SpecBlock block in spec.Blocks)
            {
                if (!AtStreet(block) || block.Material == BlockMaterial.Glass)
                    continue;
                float lost = Cascade(spec, baseline, block);
                if (best == null || lost > cascade)
                {
                    best = block;
                    cascade = lost;
                }
            }
            return best;
        }

        /// <summary>
        /// Share of the building's cells lost when <paramref name="first"/> is destroyed:
        /// its own cells, whatever detaches, and every support that then crumbles under
        /// overload within <see cref="CrumbleWindowSeconds"/> — one at a time, quickest to
        /// give way first, as in play.
        /// </summary>
        /// <param name="stopAt">Stop once this share is lost (enough to call it a weak point).</param>
        public static float Cascade(BuildingSpec spec, Dictionary<Vector2Int, CellStress> baseline, SpecBlock first, float stopAt = 1f) =>
            Cascade(spec, baseline, new[] { first }, stopAt);

        /// <summary>The same, with every one of <paramref name="first"/> destroyed at once.</summary>
        public static float Cascade(BuildingSpec spec, Dictionary<Vector2Int, CellStress> baseline, IReadOnlyList<SpecBlock> first, float stopAt = 1f)
        {
            BuildingStructure structure = spec.ToStructure();
            float total = spec.CellCount;
            int lost = 0;
            var cells = new List<Vector2Int>();
            foreach (SpecBlock block in first)
                cells.AddRange(block.Cells());
            while (cells.Count > 0 && lost / total < stopAt)
            {
                int before = structure.CellCount;
                structure.RemoveCells(cells);
                lost += before - structure.CellCount;
                cells.Clear();
                SpecBlock next = FirstToCrumble(spec, structure, baseline);
                if (next != null)
                    cells.AddRange(next.Cells());
            }
            return lost / total;
        }

        public static Dictionary<Vector2Int, CellStress> Stress(BuildingStructure structure) =>
            structure.ComputeStress(StructureDefaults.StressScanRange, StructureDefaults.ColumnLoadCapacity, StructureDefaults.ColumnMomentCapacity);

        // The overloaded block that dies first under crumble damage (within the window), or null.
        private static SpecBlock FirstToCrumble(BuildingSpec spec, BuildingStructure structure, Dictionary<Vector2Int, CellStress> baseline)
        {
            var overload = new Dictionary<SpecBlock, float>();
            foreach (KeyValuePair<Vector2Int, CellStress> kv in Stress(structure))
            {
                SpecBlock block = spec.At(kv.Key);
                if (block == null)
                    continue;
                float over = kv.Value.Overload;
                if (baseline.TryGetValue(kv.Key, out CellStress b))
                    over = Mathf.Max(0f, over - b.Overload);
                overload[block] = overload.TryGetValue(block, out float current) ? Mathf.Max(current, over) : over;
            }

            SpecBlock first = null;
            float soonest = CrumbleWindowSeconds;
            foreach (KeyValuePair<SpecBlock, float> kv in overload)
            {
                float excess = kv.Value - StructureDefaults.OverloadTolerance;
                if (excess <= 0f)
                    continue;
                float timeToDie = BlockMaterialInfo.DefaultHealth(kv.Key.Material) / (excess * StructureDefaults.CrumbleDamageRate);
                if (timeToDie < soonest)
                {
                    soonest = timeToDie;
                    first = kv.Key;
                }
            }
            return first;
        }
    }
}
