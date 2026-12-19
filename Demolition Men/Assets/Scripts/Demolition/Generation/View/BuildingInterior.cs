using System.Collections.Generic;
using UnityEngine;

namespace Demolition.Generation
{
    /// <summary>
    /// A generated building's back wall: one sprite per open or see-through cell and behind
    /// every window (<see cref="BuildingSpec.Interior"/>), so rooms read as rooms instead of a
    /// frame against the sky; one wallpaper per storey, and the props the archetype furnishes
    /// its rooms and its roof with (<see cref="BuildingSpec.Props"/>).
    /// Cosmetic only: each piece goes with a block cell and goes when that cell leaves the
    /// structure (<see cref="DestructibleBuilding.CellsRemoved"/>): smashed when the block broke,
    /// falling and breaking where it lands when it came loose (<see cref="BackgroundPiece"/>).
    /// </summary>
    public sealed class BuildingInterior : MonoBehaviour
    {
        /// <summary>Behind the blocks (0); in front of the trench back wall at the same order.</summary>
        private const int SortingOrder = -1;
        private const float Forward = -0.01f;
        /// <summary>A prop sits a hair before the wall pieces (same sorting order).</summary>
        private const float PropForward = -0.004f;
        private const string WallName = "Wall";

        private readonly Dictionary<Vector2Int, List<GameObject>> _byHost = new Dictionary<Vector2Int, List<GameObject>>();
        private DestructibleBuilding _building;

        /// <summary><paramref name="lights"/>: the building's electrics, to give lit props their
        /// glow; null where the theme's buildings are dark.</summary>
        public static void Build(DestructibleBuilding building, BuildingSpec spec, BuildingTileset tileset, BuildingLights lights = null)
        {
            List<InteriorCell> cells = spec.Interior();
            if (cells.Count == 0)
                return; // a prop, a gate: no rooms
            var interior = building.gameObject.AddComponent<BuildingInterior>();
            interior._building = building;
            var root = new GameObject("Interior").transform;
            root.SetParent(building.transform, false);
            foreach (InteriorCell cell in cells)
            {
                var go = new GameObject(WallName);
                go.transform.SetParent(root, false);
                go.transform.localPosition = new Vector3(cell.Cell.x + 0.5f, cell.Cell.y + 0.5f, Forward);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = tileset.InteriorFor(cell.Storey, cell.UnderCeiling, spec.Seed);
                sr.sortingOrder = SortingOrder;
                interior.Hang(cell.Host, go);
            }
            foreach (SpecProp prop in spec.Props)
            {
                BuildingTileset.Prop look = tileset.PropFor(prop.Name);
                if (look == null)
                    continue; // not drawn in this theme
                var go = new GameObject(prop.Name);
                go.transform.SetParent(root, false);
                go.transform.localPosition = new Vector3(prop.Rect.center.x, prop.Rect.center.y + prop.Lift, Forward + PropForward);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = look.sprite;
                sr.sortingOrder = SortingOrder;
                interior.Hang(prop.Host, go);
                if (lights != null && look.lit != null && spec.Glows(prop))
                    lights.Add(go.transform, prop, look, SortingOrder);
            }
            building.CellsRemoved += interior.OnCellsRemoved;
        }

        private void Hang(Vector2Int host, GameObject go)
        {
            if (!_byHost.TryGetValue(host, out List<GameObject> hung))
                _byHost[host] = hung = new List<GameObject>();
            hung.Add(go);
        }

        private void OnCellsRemoved(List<Vector2Int> cells)
        {
            foreach (Vector2Int cell in cells)
            {
                if (!_byHost.TryGetValue(cell, out List<GameObject> hung))
                    continue;
                _byHost.Remove(cell);
                // Still registered: the host came loose (a broken one is already gone) and falls.
                bool fell = _building.TryGetBlock(cell, out _);
                foreach (GameObject go in hung)
                {
                    if (go == null)
                        continue;
                    BlockMaterial material = go.name == WallName ? BlockMaterial.Brick : BlockMaterial.Wood;
                    if (fell)
                        BackgroundPiece.Drop(go, material);
                    else
                        BackgroundPiece.Smash(go, material);
                }
            }
        }
    }
}
