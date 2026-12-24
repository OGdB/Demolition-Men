using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Demolition.Generation
{
    /// <summary>
    /// A piece of a building's background (back wall, furniture, a ladder's rung) that came
    /// loose: it tumbles down behind the blocks and breaks where it lands, on the street or on
    /// what still stands. A piece bigger than a cell first falls apart into blocks, which break
    /// in turn. Cosmetic only: it has no body and no collider, so it never touches a player, a
    /// falling block or the structure, and online each device drops its own.
    /// </summary>
    public sealed class BackgroundPiece : MonoBehaviour
    {
        /// <summary>A piece broke here (the sound of it).</summary>
        public static event Action<BlockMaterial, Vector3> Broke;

        /// <summary>More than this many in the air (or the quality tier's limit): the rest break where they are.</summary>
        private const int MaxFalling = 150;
        /// <summary>Landing slower than this it lies there for a moment before it crumbles.</summary>
        private const float BreakSpeed = 2.5f;
        /// <summary>Fell into a pit: gone without a sound.</summary>
        private const float MaxSeconds = 5f;
        private static readonly Color Dust = new Color(0.45f, 0.42f, 0.4f);

        private static int _falling;
        private static readonly RaycastHit2D[] Hits = new RaycastHit2D[16];

        private BlockMaterial _material;
        private SpriteRenderer _sr;
        private Vector2 _velocity;
        private float _spin, _half, _wait, _age;
        private bool _landed;
        /// <summary>A block cut from a bigger piece: its sprite was made for it.</summary>
        private bool _cut;

        /// <summary>The piece's host came loose: down it goes.</summary>
        public static void Drop(GameObject go, BlockMaterial material) =>
            Drop(go, material, new Vector2(Random.Range(-0.7f, 0.7f), 0f), Random.Range(0f, 0.15f), false);

        /// <summary>The piece's host was broken: it falls apart on the spot.</summary>
        public static void Smash(GameObject go, BlockMaterial material)
        {
            if (!Split(go, material))
                Break(go, material);
        }

        private static void Drop(GameObject go, BlockMaterial material, Vector2 velocity, float delay, bool cut)
        {
            var piece = go.AddComponent<BackgroundPiece>();
            piece._material = material;
            piece._sr = go.GetComponent<SpriteRenderer>();
            piece._velocity = velocity;
            piece._spin = Random.Range(-110f, 110f);
            piece._wait = delay;
            piece._cut = cut;
            Vector3 extents = piece._sr.bounds.extents;
            piece._half = Mathf.Min(extents.x, extents.y);
            if (_falling > Mathf.Min(MaxFalling, DestructibleBuilding.FallingLimit))
                Break(go, material);
        }

        private void Awake() => _falling++;

        private void OnDestroy()
        {
            _falling--;
            if (_cut && _sr != null)
                Destroy(_sr.sprite);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_wait > 0f)
            {
                _wait -= dt;
                if (_wait <= 0f && _landed)
                    Break(gameObject, _material);
                return;
            }
            _age += dt;
            if (_age > MaxSeconds)
            {
                Destroy(gameObject);
                return;
            }
            _velocity += Physics2D.gravity * dt;
            Vector2 step = _velocity * dt;
            if (_velocity.y < 0f && Floor(-step.y, out float drop))
            {
                transform.position += new Vector3(step.x, -drop, 0f);
                Land(-_velocity.y);
                return;
            }
            transform.position += (Vector3)step;
            transform.Rotate(0f, 0f, _spin * dt);
        }

        private void Land(float speed)
        {
            if (!_cut && Split(gameObject, _material))
                return;
            if (speed >= BreakSpeed)
            {
                Break(gameObject, _material);
                return;
            }
            _landed = true;
            _wait = Random.Range(0.15f, 0.8f);
        }

        // The street, a standing block or settled rubble within this step: not a trigger, a player
        // or a falling block, and not something the piece is already inside of.
        private bool Floor(float step, out float drop)
        {
            var filter = new ContactFilter2D { useTriggers = false };
            int count = Physics2D.Raycast(transform.position, Vector2.down, filter, Hits, _half + step);
            for (int i = 0; i < count; i++)
            {
                Rigidbody2D body = Hits[i].rigidbody;
                if (Hits[i].distance <= 0f || (body != null && body.bodyType != RigidbodyType2D.Static))
                    continue;
                drop = Mathf.Max(0f, Hits[i].distance - _half);
                return true;
            }
            drop = 0f;
            return false;
        }

        // A piece bigger than a cell comes apart into blocks that hop away from its middle.
        private static bool Split(GameObject go, BlockMaterial material)
        {
            Sprite sprite = go.GetComponent<SpriteRenderer>().sprite;
            if (sprite.packed && sprite.packingMode == SpritePackingMode.Tight)
                return false; // no rectangle to cut
            Rect pixels = sprite.textureRect;
            List<RectInt> blocks = SpriteSlices.Cut((int)pixels.width, (int)pixels.height, sprite.pixelsPerUnit);
            if (blocks.Count < 2)
                return false;
            var look = go.GetComponent<SpriteRenderer>();
            Vector2 corner = sprite.textureRectOffset - sprite.pivot;
            foreach (RectInt block in blocks)
            {
                var part = new GameObject(go.name + " block");
                part.transform.SetParent(go.transform.parent, false);
                part.transform.SetPositionAndRotation(
                    go.transform.TransformPoint((corner + block.center) / sprite.pixelsPerUnit), go.transform.rotation);
                part.transform.localScale = go.transform.localScale;
                var sr = part.AddComponent<SpriteRenderer>();
                sr.sprite = Sprite.Create(sprite.texture,
                    new Rect(pixels.x + block.x, pixels.y + block.y, block.width, block.height),
                    new Vector2(0.5f, 0.5f), sprite.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                sr.color = look.color;
                sr.sortingLayerID = look.sortingLayerID;
                sr.sortingOrder = look.sortingOrder;
                float side = part.transform.position.x - go.transform.position.x;
                Drop(part, material, new Vector2(side * 1.5f + Random.Range(-0.5f, 0.5f), Random.Range(1.5f, 3f)), 0f, true);
            }
            Broke?.Invoke(material, go.transform.position);
            Destroy(go);
            return true;
        }

        private static void Break(GameObject go, BlockMaterial material)
        {
            Vector3 at = go.transform.position;
            Particles.Burst(at, material == BlockMaterial.Brick ? Dust : BlockMaterialInfo.Tint(material), 10, 4f, 0.15f, 0.65f);
            Broke?.Invoke(material, at);
            Destroy(go);
        }
    }
}
