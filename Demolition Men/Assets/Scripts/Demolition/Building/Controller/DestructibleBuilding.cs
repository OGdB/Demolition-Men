using System.Collections.Generic;
using Demolition.Core;
using UnityEngine;

namespace Demolition
{
    /// <summary>
    /// Owns one building's <see cref="BuildingStructure"/> and the live
    /// <see cref="BuildingBlock"/> instances. When a block is destroyed it re-runs the
    /// support flood-fill, tells newly-detached blocks to fall, and refreshes the
    /// cosmetic per-cell stress (lean/sag) so players can see a collapse coming.
    ///
    /// Two ways to populate:
    ///  - <b>Code-driven</b> (DemoBootstrap / tests): spawn blocks and call
    ///    <see cref="RegisterBlock(BuildingBlock, Vector2Int, bool)"/> per cell.
    ///  - <b>Hand-authored</b> (the game's building prefabs): leave
    ///    <see cref="autoScanChildren"/> on. On Start the building adopts every
    ///    child <see cref="BuildingBlock"/>, infers a cell grid from the collider
    ///    layout (multi-cell blocks like beams and platforms span several cells),
    ///    probes below ground-floor blocks for terrain to find the anchors, and
    ///    registers everything automatically. Background dressing that overlaps an
    ///    already-claimed cell becomes a cosmetic "rider" that simply falls when the
    ///    block in front of it does. Other sprites in the building that belong to no
    ///    block (a flame on a chimney) are "dressing" of the block they sit on and go
    ///    out when it leaves the structure.
    ///
    /// This is where the discrete, deterministic "which cells exist / which detached"
    /// state lives — the exact thing that would be replicated over NGO (see the
    /// design doc, §Networking). Physics is only ever touched for falling debris.
    /// </summary>
    public class DestructibleBuilding : MonoBehaviour
    {
        [Tooltip("Safety cap on how many blocks may convert to dynamic bodies in a single "
               + "collapse event. Extra detached blocks are removed without simulation.")]
        [SerializeField] private int maxSimultaneousFalling = 200;

        /// <summary>The quality tier's cap on top of <see cref="maxSimultaneousFalling"/> (Meta.Quality).</summary>
        public static int FallingLimit { get; set; } = int.MaxValue;

        [Tooltip("How far (in cells) the stress heuristic scans sideways for a load-bearing "
               + "column when deciding how much a cell should lean/sag.")]
        [SerializeField] private int stressScanRange = StructureDefaults.StressScanRange;

        [Tooltip("Carried-weight shares at which a column's stress (tremble) saturates.")]
        [SerializeField] private float columnLoadCapacity = StructureDefaults.ColumnLoadCapacity;

        [Tooltip("Net lever-arm sum at which a column's lean toward its load saturates.")]
        [SerializeField] private float columnMomentCapacity = StructureDefaults.ColumnMomentCapacity;

        [Header("Overload collapse")]
        [Tooltip("How much overload (load/capacity) beyond the intact building's baseline a "
               + "support tolerates before it starts to crumble. Below this it only trembles.")]
        [SerializeField] private float overloadTolerance = StructureDefaults.OverloadTolerance;

        [Tooltip("Health a crumbling block loses per second, per unit of overload past the "
               + "tolerance. Weak materials give way first; steel supports hold out longest.")]
        [SerializeField] private float crumbleDamageRate = StructureDefaults.CrumbleDamageRate;

        [Tooltip("Seconds between crumble damage ticks (each tick also puffs dust, so this "
               + "paces the visual crumble).")]
        [SerializeField] private float crumbleTickInterval = 0.25f;

        [Header("Hand-authored buildings (auto-scan)")]
        [Tooltip("On Start, adopt every BuildingBlock in children that no code registered "
               + "explicitly: infer the cell grid from collider layout and register it.")]
        [SerializeField] private bool autoScanChildren = true;

        [Tooltip("World size of one structural cell. The hand-built prefabs use 1-unit "
               + "bricks; beams/platforms span a whole number of cells.")]
        [SerializeField] private float cellSize = 1f;

        [Tooltip("How far below a block to look for non-building static colliders "
               + "(terrain). Blocks resting on ground become the anchors.")]
        [SerializeField] private float anchorProbeDepth = 0.35f;

        // A block footprint larger than this is almost certainly a mis-scaled collider;
        // clamp so one bad asset can't allocate a million cells.
        private const int MaxFootprintCells = 32;

        private readonly BuildingStructure _structure = new BuildingStructure();
        private readonly Dictionary<Vector2Int, BuildingBlock> _blocks =
            new Dictionary<Vector2Int, BuildingBlock>();

        // Cosmetic background blocks that overlap an already-claimed cell: not
        // structural, they just fall when their host block goes.
        private readonly Dictionary<BuildingBlock, List<BuildingBlock>> _riders =
            new Dictionary<BuildingBlock, List<BuildingBlock>>();

        // Sprites that belong to no block, by the block they sit on: they go out with it.
        private readonly Dictionary<BuildingBlock, List<GameObject>> _dressing =
            new Dictionary<BuildingBlock, List<GameObject>>();
        private static readonly Color Smoke = new Color(0.35f, 0.35f, 0.38f);

        // Stress/overload present in the intact building (e.g. a roof over a hollow
        // interior). Only damage-induced strain beyond this baseline is shown to the
        // player or allowed to crumble a support, so pristine buildings are stable.
        private Dictionary<Vector2Int, CellStress> _baseline;

        // Blocks giving way, with the health they lose per second: overloaded past their
        // baseline by more than the tolerance, or groaning (below). Rebuilt on every
        // destruction event; drained by the crumble tick in Update.
        private readonly Dictionary<BuildingBlock, float> _crumbling =
            new Dictionary<BuildingBlock, float>();
        private readonly List<KeyValuePair<BuildingBlock, float>> _crumbleScratch =
            new List<KeyValuePair<BuildingBlock, float>>();
        private float _crumbleTimer;

        // Badly damaged blocks that hold up a big part on their own (StructureDefaults.GroanHealth),
        // with the health they lose per second: the health they had when it started over GroanSeconds.
        private Dictionary<BuildingBlock, float> _groaning = new Dictionary<BuildingBlock, float>();
        // What stands on them, still standing: it leans, shakes and sheds dust.
        private readonly List<BuildingBlock> _heldByGroaning = new List<BuildingBlock>();
        private const float GroanPuffsPerSecond = 25f;
        private static readonly Color GroanDust = new Color(0.75f, 0.7f, 0.6f, 0.8f);

        // Player who last destroyed a block here. Gets the credit when a block dies with
        // no instigator of its own (overload crumble).
        private int _lastInstigator = -1;

        public int StandingBlockCount => _structure.CellCount;

        /// <summary>Index in <c>LevelLayout.Buildings</c> (set by <c>LevelBuilder</c>), -1 for a
        /// hand-made building. Online messages address buildings by it.</summary>
        public int NetIndex
        {
            get => _netIndex;
            set
            {
                _netIndex = value;
                if (value >= 0)
                    _byNetIndex[value] = this;
            }
        }

        private int _netIndex = -1;
        private static readonly Dictionary<int, DestructibleBuilding> _byNetIndex = new Dictionary<int, DestructibleBuilding>();

        /// <summary>A building of the current level that is loaded on this device.</summary>
        public static bool TryGetByNetIndex(int index, out DestructibleBuilding building) =>
            _byNetIndex.TryGetValue(index, out building) && building != null;

        public static IEnumerable<DestructibleBuilding> Loaded => _byNetIndex.Values;

        /// <summary>Started: its structure takes damage and detaches like any other.</summary>
        public bool IsReady => _baseline != null;

        public bool TryGetBlock(Vector2Int cell, out BuildingBlock block) => _blocks.TryGetValue(cell, out block);

        /// <summary>Every block still standing, once each (a beam holds several cells).</summary>
        public IEnumerable<BuildingBlock> StandingBlocks
        {
            get
            {
                var seen = new HashSet<BuildingBlock>();
                foreach (BuildingBlock block in _blocks.Values)
                    if (block != null && !block.IsFalling && !block.IsRubble && seen.Add(block))
                        yield return block;
            }
        }

        /// <summary>Cells that just left the standing structure (destroyed, or detached and
        /// falling). Cosmetics hung on them (the back wall) go with them.</summary>
        public event System.Action<List<Vector2Int>> CellsRemoved;

        /// <summary>Order-free hash of the standing cells: online, both devices compare it
        /// to catch a desync (docs/multiplayer.md §3).</summary>
        public int StandingHash()
        {
            int hash = 0;
            foreach (Vector2Int cell in _structure.Cells)
                hash += (cell.x * 73856093) ^ (cell.y * 19349663);
            return hash;
        }

        private void OnDestroy()
        {
            if (_netIndex >= 0 && _byNetIndex.TryGetValue(_netIndex, out DestructibleBuilding registered) && registered == this)
                _byNetIndex.Remove(_netIndex);
        }

        /// <summary>Detached blocks burst into dust instead of falling (gates that must
        /// clear the street, not pile up in it).</summary>
        public bool CrumbleDetached { get; set; }
        public int InitialCellCount { get; private set; }

        /// <summary>Fraction of the building destroyed or collapsed, 0..1.</summary>
        public float DestroyedFraction =>
            InitialCellCount == 0 ? 0f : 1f - (float)StandingBlockCount / InitialCellCount;

        /// <summary>Register a code-spawned block occupying a single cell.</summary>
        public void RegisterBlock(BuildingBlock block, Vector2Int coord, bool isAnchor)
        {
            _scratchCoords.Clear();
            _scratchCoords.Add(coord);
            RegisterBlock(block, _scratchCoords, isAnchor);
        }

        private readonly List<Vector2Int> _scratchCoords = new List<Vector2Int>();

        /// <summary>Register a block occupying several cells (a rigid beam/platform/wall
        /// piece). Glass registers as fragile: it hangs in its frame but nothing can
        /// rest on it. Anchor blocks anchor every cell they occupy.</summary>
        public void RegisterBlock(BuildingBlock block, List<Vector2Int> coords, bool isAnchor)
        {
            for (int i = 0; i < coords.Count; i++)
            {
                _structure.AddCell(coords[i], isAnchor, block.Material == BlockMaterial.Glass);
                _blocks[coords[i]] = block;
            }
            InitialCellCount += coords.Count;
        }

        private void Start()
        {
            // Runs after a code-driven spawner has registered every block; if nothing
            // did, this is a hand-authored building — adopt the children.
            if (autoScanChildren && _structure.CellCount == 0)
                ScanChildren();
            DropUnsupported();

            _baseline = new Dictionary<Vector2Int, CellStress>();
            foreach (var kv in _structure.ComputeStress(stressScanRange, columnLoadCapacity, columnMomentCapacity))
                _baseline[kv.Key] = kv.Value;

            if (InitialCellCount > 0)
                DestructionEvents.RaiseBuildingReady(InitialCellCount);
        }

        // Blocks that never touched the rest (a gap in a hand-made prefab, a piece that
        // didn't snap onto the grid) fall now instead of floating until the first hit.
        private void DropUnsupported()
        {
            List<Vector2Int> loose = _structure.RemoveUnsupported();
            if (loose.Count > 0)
                CellsRemoved?.Invoke(loose);
            for (int i = 0; i < loose.Count; i++)
            {
                if (!_blocks.TryGetValue(loose[i], out BuildingBlock block))
                    continue;
                _blocks.Remove(loose[i]);
                InitialCellCount--;
#if UNITY_EDITOR
                Debug.LogWarning($"{name}: block '{block.name}' isn't connected to the ground or the rest of the building, so it falls at start.", block);
#endif
                block.MarkCredited();
                ReleaseAttached(block);
                block.BeginFalling();
            }
        }

        private void Update()
        {
            if (_heldByGroaning.Count > 0 && Random.value < GroanPuffsPerSecond * Time.deltaTime)
            {
                BuildingBlock block = _heldByGroaning[Random.Range(0, _heldByGroaning.Count)];
                if (block != null)
                    Particles.Burst(block.transform.position + Vector3.down * 0.5f, GroanDust, 5, 1.5f, 0.14f, 0.8f);
            }

            // Online, overload crumble is the host's damage like any other.
            if (_crumbling.Count == 0 || NetRole.IsClient)
            {
                _crumbleTimer = 0f;
                return;
            }

            _crumbleTimer += Time.deltaTime;
            if (_crumbleTimer < crumbleTickInterval)
                return;
            float elapsed = _crumbleTimer;
            _crumbleTimer = 0f;

            // Damage through the normal destruction pipeline, off a snapshot: a death
            // mid-loop re-enters OnBlockDestroyed and rebuilds _crumbling.
            _crumbleScratch.Clear();
            foreach (var kv in _crumbling)
                _crumbleScratch.Add(kv);
            for (int i = 0; i < _crumbleScratch.Count; i++)
            {
                BuildingBlock block = _crumbleScratch[i].Key;
                if (block == null || block.IsFalling || block.IsRubble)
                    continue;
                block.TakeDamage(_crumbleScratch[i].Value * elapsed, -1, Ranked.HitCause.Crumble);
            }
        }

        // ---------------- Hand-authored building scan ----------------

        private struct ScanEntry
        {
            public BuildingBlock Block;
            public Bounds Aabb;
            public bool Background;
        }

        private void ScanChildren()
        {
            var entries = new List<ScanEntry>();
            foreach (var block in GetComponentsInChildren<BuildingBlock>())
            {
                if (block.IsRegistered)
                    continue;
                // Nested buildings own their own blocks.
                if (block.GetComponentInParent<DestructibleBuilding>() != this)
                    continue;
                if (!TryGetWorldAabb(block, out Bounds aabb))
                    continue;
                entries.Add(new ScanEntry
                {
                    Block = block,
                    Aabb = aabb,
                    Background = block.name.IndexOf("bg", System.StringComparison.OrdinalIgnoreCase) >= 0,
                });
            }
            if (entries.Count == 0)
                return;

            Vector2 origin = new Vector2(float.MaxValue, float.MaxValue);
            foreach (var e in entries)
                origin = Vector2.Min(origin, e.Aabb.min);

            // Foreground and bigger pieces claim their cells first so overlapping
            // background dressing can't steal a structural cell from a wall.
            entries.Sort((a, b) =>
            {
                if (a.Background != b.Background) return a.Background ? 1 : -1;
                float areaA = a.Aabb.size.x * a.Aabb.size.y;
                float areaB = b.Aabb.size.x * b.Aabb.size.y;
                if (!Mathf.Approximately(areaA, areaB)) return areaB.CompareTo(areaA);
                if (a.Aabb.min.y != b.Aabb.min.y) return a.Aabb.min.y.CompareTo(b.Aabb.min.y);
                return a.Aabb.min.x.CompareTo(b.Aabb.min.x);
            });

            var claimed = new Dictionary<Vector2Int, BuildingBlock>();
            var cellsOf = new Dictionary<BuildingBlock, List<Vector2Int>>();
            var riders = new List<(BuildingBlock rider, BuildingBlock host)>();

            foreach (var e in entries)
            {
                // Quantize: whole-cell footprint size, min-corner rounded onto the grid.
                // Hand-placed rows drift a few % per block; rounding against a shared
                // origin keeps touching blocks in adjacent cells.
                int w = Mathf.Clamp(Mathf.RoundToInt(e.Aabb.size.x / cellSize), 1, MaxFootprintCells);
                int h = Mathf.Clamp(Mathf.RoundToInt(e.Aabb.size.y / cellSize), 1, MaxFootprintCells);
                int i0 = Mathf.RoundToInt((e.Aabb.min.x - origin.x) / cellSize);
                int j0 = Mathf.RoundToInt((e.Aabb.min.y - origin.y) / cellSize);

                var cells = new List<Vector2Int>(w * h);
                BuildingBlock overlapHost = null;
                for (int i = 0; i < w; i++)
                {
                    for (int j = 0; j < h; j++)
                    {
                        var c = new Vector2Int(i0 + i, j0 + j);
                        if (claimed.TryGetValue(c, out var owner))
                        {
                            overlapHost = owner;
                            continue;
                        }
                        claimed[c] = e.Block;
                        cells.Add(c);
                    }
                }

                if (cells.Count > 0)
                    cellsOf[e.Block] = cells;
                else if (overlapHost != null)
                    riders.Add((e.Block, overlapHost));
            }

            // Anchors: blocks with terrain (a non-building, non-dynamic collider)
            // directly underneath. If nothing at all touches ground — a floating or
            // mid-air arrangement — fall back to anchoring the lowest row so the
            // building still stands until hit.
            Physics2D.SyncTransforms();
            AdoptDressing(cellsOf);
            var anchored = new HashSet<BuildingBlock>();
            foreach (var kv in cellsOf)
            {
                if (TryGetWorldAabb(kv.Key, out Bounds aabb) && HasGroundBelow(aabb))
                    anchored.Add(kv.Key);
            }
            if (anchored.Count == 0)
            {
                int minJ = int.MaxValue;
                foreach (var kv in cellsOf)
                    for (int i = 0; i < kv.Value.Count; i++)
                        minJ = Mathf.Min(minJ, kv.Value[i].y);
                foreach (var kv in cellsOf)
                    for (int i = 0; i < kv.Value.Count; i++)
                        if (kv.Value[i].y == minJ)
                        {
                            anchored.Add(kv.Key);
                            break;
                        }
            }

            foreach (var kv in cellsOf)
            {
                kv.Key.Initialise(this, kv.Value);
                RegisterBlock(kv.Key, kv.Value, anchored.Contains(kv.Key));
            }

            // Riders stay outside the cell bookkeeping entirely (they are never in
            // StandingBlockCount), so they must not inflate InitialCellCount either —
            // otherwise a pristine building already reads as partially destroyed.
            foreach (var (rider, host) in riders)
            {
                rider.Initialise(this, null);
                if (!_riders.TryGetValue(host, out var list))
                    _riders[host] = list = new List<BuildingBlock>();
                list.Add(rider);
            }
        }

        private readonly Collider2D[] _probeHits = new Collider2D[16];

        // Sprites under the building that belong to no block and to nothing else with a job
        // of its own: a flame on a chimney. Each hangs on the block it sits on (or, failing
        // that, is drawn over). They aren't structure, so their solid colliders go; a
        // trigger (a trap) keeps working.
        private void AdoptDressing(Dictionary<BuildingBlock, List<Vector2Int>> structural)
        {
            foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>())
            {
                GameObject go = sprite.gameObject;
                if (!IsDressing(go.transform) || go.GetComponentInChildren<BuildingBlock>(true) != null)
                    continue;
                Bounds b = sprite.bounds;
                BuildingBlock host = BlockAt(new Vector2(b.center.x, b.min.y - 0.1f), structural)
                                     ?? BlockAt(b.center, structural);
                if (host == null)
                    continue;

                foreach (Collider2D col in go.GetComponents<Collider2D>())
                    if (!col.isTrigger)
                        col.enabled = false;
                var body = go.GetComponent<Rigidbody2D>();
                if (body != null)
                    body.simulated = false;
                if (!_dressing.TryGetValue(host, out var list))
                    _dressing[host] = list = new List<GameObject>();
                list.Add(go);
            }
        }

        // Nothing between it and the building has a script: not a block's sprite, not a
        // nested building, not something like a pickup.
        private bool IsDressing(Transform t)
        {
            for (; t != null && t != transform; t = t.parent)
                foreach (MonoBehaviour behaviour in t.GetComponents<MonoBehaviour>())
                    if (behaviour != null)
                        return false;
            return t == transform;
        }

        private BuildingBlock BlockAt(Vector2 point, Dictionary<BuildingBlock, List<Vector2Int>> structural)
        {
            ContactFilter2D filter = ContactFilter2D.noFilter;
            filter.useTriggers = false;
            int count = Physics2D.OverlapPoint(point, filter, _probeHits);
            for (int i = 0; i < count; i++)
            {
                BuildingBlock block = _probeHits[i] != null ? _probeHits[i].GetComponentInParent<BuildingBlock>() : null;
                if (block != null && structural.ContainsKey(block))
                    return block;
            }
            return null;
        }

        private bool HasGroundBelow(Bounds aabb)
        {
            var centre = new Vector2(aabb.center.x, aabb.min.y - anchorProbeDepth * 0.5f);
            var size = new Vector2(Mathf.Max(0.1f, aabb.size.x * 0.9f), anchorProbeDepth);
            ContactFilter2D filter = ContactFilter2D.noFilter;
            filter.useTriggers = false;

            int count = Physics2D.OverlapBox(centre, size, 0f, filter, _probeHits);
            for (int i = 0; i < count; i++)
            {
                var hit = _probeHits[i];
                if (hit == null || hit.isTrigger)
                    continue;
                if (hit.GetComponentInParent<BuildingBlock>() != null)
                    continue; // another block (this or a neighbouring building) is not ground
                var rb = hit.attachedRigidbody;
                if (rb != null && rb.bodyType == RigidbodyType2D.Dynamic)
                    continue; // players/debris don't count as ground
                return true;
            }
            return false;
        }

        /// <summary>
        /// World-space AABB of the block's solid colliders, computed from collider
        /// geometry (not <c>Collider2D.bounds</c>, which is stale before the first
        /// physics step). Handles rotated blocks — the platforms are 1×2 boxes laid
        /// sideways. Falls back to the sprite bounds for exotic collider types.
        /// </summary>
        private static bool TryGetWorldAabb(BuildingBlock block, out Bounds bounds)
        {
            bounds = default;
            bool has = false;
            foreach (var col in block.GetComponentsInChildren<Collider2D>())
            {
                if (col.isTrigger)
                    continue;
                if (!TryColliderAabb(col, out Bounds b))
                    continue;
                if (!has) { bounds = b; has = true; }
                else bounds.Encapsulate(b);
            }
            if (!has)
            {
                var sr = block.GetComponentInChildren<SpriteRenderer>();
                if (sr != null) { bounds = sr.bounds; has = true; }
            }
            return has && bounds.size.x > 0.001f && bounds.size.y > 0.001f;
        }

        private static bool TryColliderAabb(Collider2D col, out Bounds bounds)
        {
            Transform t = col.transform;
            if (col is BoxCollider2D box)
            {
                Vector2 half = box.size * 0.5f;
                bounds = new Bounds(t.TransformPoint(box.offset + new Vector2(-half.x, -half.y)), Vector3.zero);
                bounds.Encapsulate(t.TransformPoint(box.offset + new Vector2(half.x, -half.y)));
                bounds.Encapsulate(t.TransformPoint(box.offset + new Vector2(-half.x, half.y)));
                bounds.Encapsulate(t.TransformPoint(box.offset + new Vector2(half.x, half.y)));
                return true;
            }
            if (col is PolygonCollider2D poly)
            {
                bool any = false;
                bounds = default;
                for (int p = 0; p < poly.pathCount; p++)
                {
                    foreach (var point in poly.GetPath(p))
                    {
                        Vector3 wp = t.TransformPoint(point + poly.offset);
                        if (!any) { bounds = new Bounds(wp, Vector3.zero); any = true; }
                        else bounds.Encapsulate(wp);
                    }
                }
                return any;
            }
            if (col is CapsuleCollider2D capsule)
            {
                Vector2 half = capsule.size * 0.5f;
                bounds = new Bounds(t.TransformPoint(capsule.offset + new Vector2(-half.x, -half.y)), Vector3.zero);
                bounds.Encapsulate(t.TransformPoint(capsule.offset + new Vector2(half.x, half.y)));
                return true;
            }
            bounds = col.bounds; // may be stale pre-physics, but better than nothing
            return bounds.size.x > 0.001f;
        }

        // ---------------- Destruction ----------------

        /// <summary>Called by a standing <see cref="BuildingBlock"/> that lost health and is still there.</summary>
        internal void OnBlockDamaged(BuildingBlock block)
        {
            if (!_groaning.ContainsKey(block) && Groans(block, out _))
                RefreshStressVisuals();
        }

        // Too far gone for all it holds up. The ranked server judges the same (RunVerifier.Groans).
        private bool Groans(BuildingBlock block, out List<Vector2Int> held)
        {
            held = block.HealthFraction <= StructureDefaults.GroanHealth ? _structure.HeldBy(block.Coords) : null;
            return held != null && held.Count >= StructureDefaults.GroanCells;
        }

        /// <summary>Called by a <see cref="BuildingBlock"/> when its health reaches zero.</summary>
        public void OnBlockDestroyed(BuildingBlock block)
        {
            ReleaseAttached(block);

            if (block.Coords.Count == 0)
            {
                // A cosmetic rider died on its own — no structural consequence.
                RemoveRiderMembership(block);
                return;
            }

            int instigator = block.LastInstigator >= 0 ? block.LastInstigator : _lastInstigator;
            _lastInstigator = instigator;

            // A block that already fell has no standing cells left; only count real removals.
            int removed = 0;
            for (int i = 0; i < block.Coords.Count; i++)
                if (_blocks.Remove(block.Coords[i]))
                    removed++;

            List<Vector2Int> detached = _structure.RemoveCells(block.Coords,
                cell => _blocks.TryGetValue(cell, out BuildingBlock on) ? on.Coords : null);
            if (CellsRemoved != null)
            {
                var gone = new List<Vector2Int>(block.Coords);
                gone.AddRange(detached);
                CellsRemoved(gone);
            }

            // Group detached cells into distinct blocks (a rigid block's cells always
            // detach together).
            var fallers = new List<BuildingBlock>();
            var collapsed = new List<BlockMaterial>();
            for (int i = 0; i < detached.Count; i++)
            {
                if (!_blocks.TryGetValue(detached[i], out var detachedBlock))
                    continue;
                _blocks.Remove(detached[i]);
                removed++;
                collapsed.Add(detachedBlock.Material);
                if (!fallers.Contains(detachedBlock))
                    fallers.Add(detachedBlock);
            }

            if (removed > 0)
                DestructionEvents.RaiseStandingCellsRemoved(_netIndex, removed);
            if (collapsed.Count > 0)
                DestructionEvents.RaiseCollapsed(new CollapseInfo(instigator, collapsed, block.transform.position));

            int fallen = 0;
            for (int i = 0; i < fallers.Count; i++)
            {
                fallers[i].MarkCredited();
                ReleaseAttached(fallers[i]);
                if (CrumbleDetached)
                {
                    Particles.Burst(fallers[i].transform.position, BlockMaterialInfo.Tint(fallers[i].Material), 10, 3.5f, 0.16f, 0.6f);
                    fallers[i].Vanish();
                }
                else if (fallen < Mathf.Min(maxSimultaneousFalling, FallingLimit))
                {
                    fallers[i].BeginFalling();
                    fallen++;
                }
                else
                {
                    // Over the cap: drop it without adding a dynamic body.
                    fallers[i].Vanish();
                }
            }

            RefreshStressVisuals();
        }

        // The host left the structure: its riders fall, its dressing goes out in a puff of smoke.
        private void ReleaseAttached(BuildingBlock host)
        {
            if (_dressing.TryGetValue(host, out var dressing))
            {
                _dressing.Remove(host);
                foreach (GameObject go in dressing)
                {
                    if (go == null)
                        continue;
                    Particles.Burst(go.transform.position, Smoke, 8, 2f, 0.16f, 0.6f);
                    Destroy(go);
                }
            }

            if (!_riders.TryGetValue(host, out var list))
                return;
            _riders.Remove(host);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] == null)
                    continue;
                // Cosmetic dressing falling with its host isn't the player's doing.
                list[i].MarkCredited();
                list[i].BeginFalling();
            }
        }

        private void RemoveRiderMembership(BuildingBlock rider)
        {
            foreach (var kv in _riders)
            {
                if (kv.Value.Remove(rider))
                    return;
            }
        }

        /// <summary>
        /// Recompute per-cell stress, push lean/sag targets to the surviving blocks, and
        /// collect which supports now give way: overloaded past their baseline, or too
        /// damaged for what they hold. A multi-cell block shows its worst cell's stress.
        /// Fully deterministic from the structure state and the blocks' health, so networked
        /// clients can run it locally with no extra sync.
        /// </summary>
        private void RefreshStressVisuals()
        {
            Dictionary<Vector2Int, CellStress> stress =
                _structure.ComputeStress(stressScanRange, columnLoadCapacity, columnMomentCapacity);

            var worst = new Dictionary<BuildingBlock, CellStress>();
            foreach (var kv in _blocks)
            {
                float s = 0f, lean = 0f, drift = 0f, over = 0f;
                if (stress.TryGetValue(kv.Key, out CellStress cs))
                {
                    s = cs.Stress;
                    lean = cs.Lean;
                    drift = cs.Drift;
                    over = cs.Overload;
                }
                if (_baseline != null && _baseline.TryGetValue(kv.Key, out CellStress baseline))
                {
                    s = Mathf.Max(0f, s - baseline.Stress);
                    over = Mathf.Max(0f, over - baseline.Overload);
                }
                // A support pushed past capacity must read as stressed (tremble) even
                // when its clamped stress was already saturated at baseline.
                s = Mathf.Max(s, Mathf.Min(1f, over));

                worst.TryGetValue(kv.Value, out CellStress current);
                if (s > current.Stress)
                {
                    current.Stress = s;
                    current.Lean = lean;
                    current.Drift = drift;
                }
                current.Overload = Mathf.Max(current.Overload, over);
                worst[kv.Value] = current;
            }

            var before = new HashSet<BuildingBlock>(_crumbling.Keys);
            Dictionary<BuildingBlock, float> groaned = _groaning;
            _groaning = new Dictionary<BuildingBlock, float>();
            _heldByGroaning.Clear();
            _crumbling.Clear();
            BuildingBlock creaks = null;
            foreach (var kv in worst)
            {
                BuildingBlock block = kv.Key;
                ShowStress(block, kv.Value.Stress, kv.Value.Lean, kv.Value.Drift, kv.Value.Overload);
                float rate = Mathf.Max(0f, kv.Value.Overload - overloadTolerance) * crumbleDamageRate;
                bool creaking = before.Contains(block);
                if (Groans(block, out List<Vector2Int> held))
                {
                    if (!groaned.TryGetValue(block, out float groan))
                    {
                        groan = block.Health / StructureDefaults.GroanSeconds;
                        creaking = false;
                    }
                    _groaning[block] = groan;
                    rate = Mathf.Max(rate, groan);
                    foreach (Vector2Int cell in held)
                        if (_blocks.TryGetValue(cell, out BuildingBlock on) && !_heldByGroaning.Contains(on))
                            _heldByGroaning.Add(on);
                }
                if (rate <= 0f)
                    continue;
                _crumbling[block] = rate;
                if (!creaking)
                    creaks = block;
            }

            // Over the stress of the loop above, whatever order it went in: what they hold tips away from them.
            foreach (BuildingBlock block in _groaning.Keys)
            {
                float side = 0f;
                foreach (BuildingBlock held in _heldByGroaning)
                    side += held.transform.position.x - block.transform.position.x;
                side = side < 0f ? -1f : 1f;
                ShowStress(block, 1f, -side * 0.4f, 0f, 2f);
                foreach (BuildingBlock held in _heldByGroaning)
                    ShowStress(held, 1f, -side * 0.4f, side * 0.6f, 1f);
            }

            if (creaks != null)
                DestructionEvents.RaiseCreaked(creaks.transform.position);
        }

        // Background riders mirror their host so a wall and its dressing lean as one.
        private void ShowStress(BuildingBlock block, float stress, float lean, float drift, float overload)
        {
            block.SetStress(stress, lean, drift, overload);
            if (_riders.TryGetValue(block, out var riderList))
                for (int i = 0; i < riderList.Count; i++)
                    if (riderList[i] != null)
                        riderList[i].SetStress(stress, lean, drift, overload);
        }
    }
}
