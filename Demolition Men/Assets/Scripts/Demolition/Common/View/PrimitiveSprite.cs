using UnityEngine;

namespace Demolition
{
    /// <summary>Generates cached primitive sprites (unit square, disc, ring) for the test
    /// scene, so the demo needs no imported art. The disc/ring are exactly 1 world unit in
    /// diameter at scale 1 — scale by (radius * 2) to match a physics circle.</summary>
    public static class PrimitiveSprite
    {
        private static Sprite _unit;
        private static Sprite _disc;
        private static Sprite _ring;

        public static Sprite Unit()
        {
            if (_unit != null)
                return _unit;

            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();

            _unit = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f, 0,
                SpriteMeshType.FullRect);
            _unit.name = "UnitSprite";
            return _unit;
        }

        /// <summary>Black/white 2×2 checker, half a unit per square, pivot at the bottom
        /// centre. Meant for <see cref="SpriteDrawMode.Tiled"/> (finish-line banner).</summary>
        public static Sprite Checker()
        {
            if (_checker != null)
                return _checker;

            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
            };
            tex.SetPixels(new[] { Color.white, Color.black, Color.black, Color.white });
            tex.Apply();

            _checker = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0f), 2f, 0,
                SpriteMeshType.FullRect);
            _checker.name = "CheckerSprite";
            return _checker;
        }

        private static Sprite _checker;
        private static Sprite _hazard;

        /// <summary>Yellow/black diagonal warning stripes, for tiled UI images.</summary>
        public static Sprite Hazard()
        {
            if (_hazard != null)
                return _hazard;

            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
            };
            var yellow = new Color(1f, 0.8f, 0.1f);
            var black = new Color(0.12f, 0.12f, 0.12f);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    tex.SetPixel(x, y, (x + y) % size < size / 2 ? yellow : black);
            tex.Apply();

            _hazard = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 50f, 0,
                SpriteMeshType.FullRect);
            _hazard.name = "HazardSprite";
            return _hazard;
        }

        private const int CrackVariants = 3;
        private static readonly Sprite[] _cracks = new Sprite[3 * CrackVariants];

        /// <summary>Pixel crack overlay, 1 unit square: stage 1..3 (each adds to the last),
        /// a few variants so neighbouring blocks don't crack alike.</summary>
        public static Sprite Cracks(int stage, int variant)
        {
            stage = Mathf.Clamp(stage, 1, 3);
            variant = ((variant % CrackVariants) + CrackVariants) % CrackVariants;
            int index = (stage - 1) * CrackVariants + variant;
            if (_cracks[index] != null)
                return _cracks[index];

            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp,
            };
            var pixels = new Color[size * size];
            var dark = new Color(0.08f, 0.06f, 0.05f, 0.85f);
            var rng = new System.Random(1000 + variant);
            int[] linesPerStage = { 2, 3, 4 };
            for (int s = 0; s < stage; s++)
            {
                for (int line = 0; line < linesPerStage[s]; line++)
                {
                    // A jagged walk from near the centre towards a random edge.
                    float x = size * 0.5f + rng.Next(-6, 7), y = size * 0.5f + rng.Next(-6, 7);
                    float angle = (float)(rng.NextDouble() * Mathf.PI * 2f);
                    int length = 6 + s * 5 + rng.Next(0, 6);
                    for (int step = 0; step < length; step++)
                    {
                        angle += (float)(rng.NextDouble() - 0.5) * 0.9f;
                        x += Mathf.Cos(angle);
                        y += Mathf.Sin(angle);
                        int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
                        if (px < 0 || py < 0 || px >= size || py >= size)
                            break;
                        pixels[py * size + px] = dark;
                    }
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();
            _cracks[index] = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
            _cracks[index].name = $"Cracks{stage}_{variant}";
            return _cracks[index];
        }

        /// <summary>Soft-edged filled circle.</summary>
        public static Sprite Disc()
        {
            if (_disc == null)
            {
                _disc = CreateCircleSprite(filled: true);
                _disc.name = "DiscSprite";
            }
            return _disc;
        }

        /// <summary>Thin circle outline — used to show the punch overlap area.</summary>
        public static Sprite Ring()
        {
            if (_ring == null)
            {
                _ring = CreateCircleSprite(filled: false);
                _ring.name = "RingSprite";
            }
            return _ring;
        }

        private static Sprite CreateCircleSprite(bool filled)
        {
            const int size = 64;
            const float ringWidth = 2.5f;
            float centre = (size - 1) * 0.5f;
            float radius = size * 0.5f - 1.5f;

            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
            };

            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float r = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre));
                    float a = filled
                        ? Mathf.Clamp01((radius - r) / 1.5f)
                        : Mathf.Clamp01(1f - Mathf.Abs(radius - r) / ringWidth);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply();

            // pixelsPerUnit = diameter in pixels → the circle is exactly 1 unit across.
            return Sprite.Create(tex, new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f), radius * 2f);
        }
    }
}
