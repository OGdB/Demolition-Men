using System.Collections.Generic;
using Demolition.Generation;
using Demolition.Levels;
using TMPro;
using UnityEngine;

namespace Demolition.Run
{
    /// <summary>The tutorial's steel gates: plates of the first theme's steel with what opens it
    /// painted down the middle. It bursts apart when it opens.</summary>
    [RequireComponent(typeof(TutorialGate))]
    public sealed class TutorialGateView : MonoBehaviour
    {
        // Behind the players (10), over the plates' own order.
        private const int BoardOrder = 3;

        private readonly List<Vector3> _plates = new List<Vector3>();

        private void Awake()
        {
            BuildingTileset tileset = GameConfig.Instance.themes[0].tileset;
            for (int x = 0; x < (int)TutorialGate.Width; x++)
            {
                for (int y = 0; y < (int)TutorialGate.Height; y++)
                {
                    var plate = new GameObject("Plate");
                    plate.transform.SetParent(transform, false);
                    plate.transform.localPosition = new Vector3(x + 0.5f - TutorialGate.Width * 0.5f, y + 0.5f, 0f);
                    tileset.Dress(plate, new SpecBlock { Kind = TileKind.Steel, Rect = new RectInt(x, y, 1, 1), Variant = x + y });
                    _plates.Add(plate.transform.position);
                }
            }

            var middle = new Vector3(0f, TutorialGate.Height * 0.5f, 0f);
            Board("Stripes", PrimitiveSprite.Hazard(), Color.white, new Vector2(1.4f, 4.2f), middle, BoardOrder);
            Board("Board", PrimitiveSprite.Unit(), UiFactory.Ink, new Vector2(1.1f, 3.9f), middle, BoardOrder + 1);

            var label = new GameObject("Label").AddComponent<TextMeshPro>();
            label.transform.SetParent(transform, false);
            label.transform.localPosition = middle;
            label.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            if (UiFactory.DisplayFont != null)
                label.font = UiFactory.DisplayFont;
            label.rectTransform.sizeDelta = new Vector2(3.7f, 1f);
            label.enableAutoSizing = true;
            label.fontSizeMin = 2f;
            label.fontSizeMax = 9f;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.alignment = TextAlignmentOptions.Center;
            label.color = UiFactory.Gold;
            label.text = GetComponent<TutorialGate>().Key == GateKey.Dynamite ? "TNT" : "ACTION";
            label.sortingOrder = BoardOrder + 2;

            GetComponent<TutorialGate>().Opened += OnOpened;
        }

        private void Board(string part, Sprite sprite, Color color, Vector2 size, Vector3 at, int order)
        {
            var sr = new GameObject(part).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(transform, false);
            sr.transform.localPosition = at;
            sr.sprite = sprite;
            sr.color = color;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = order;
        }

        private void OnOpened()
        {
            foreach (Vector3 plate in _plates)
                Particles.Burst(plate, BlockMaterialInfo.Tint(BlockMaterial.Metal), 12, 6f, 0.18f, 0.8f);
            UiAudio.Slam();
        }
    }
}
