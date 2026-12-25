using Demolition.Ranked;
using Demolition.Run;
using UnityEngine;

namespace Demolition
{
    /// <summary>While a player aims TNT: dots along its flight up to the first thing it hits, and
    /// there a ring as wide as the blast wrecks.</summary>
    public sealed class ThrowArc : MonoBehaviour
    {
        private const float DotEvery = 0.07f; // seconds of flight
        private const float DotSize = 0.18f;
        private const float StickRadius = 0.2f;
        private const int SortingOrder = 63; // over everything in the level

        private readonly SpriteRenderer[] _dots = new SpriteRenderer[(int)(RankedRules.Fuse / DotEvery)];
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[16];
        private SpriteRenderer _ring;
        private Transform _root;

        private void Awake()
        {
            _root = new GameObject("ThrowArc").transform;
            for (int i = 0; i < _dots.Length; i++)
                _dots[i] = Draw("Dot", PrimitiveSprite.Disc(), DotSize, Color.white);
            _ring = Draw("Blast", PrimitiveSprite.Ring(), RankedRules.BlastRadius * 2f, new Color(1f, 0.45f, 0.15f));
        }

        private void OnDestroy()
        {
            if (_root != null)
                Destroy(_root.gameObject);
        }

        private SpriteRenderer Draw(string part, Sprite sprite, float size, Color color)
        {
            var sr = new GameObject(part).AddComponent<SpriteRenderer>();
            sr.transform.SetParent(_root, false);
            sr.transform.localScale = Vector3.one * size;
            sr.sprite = sprite;
            sr.sharedMaterial = UnlitSprite.Material;
            sr.color = color;
            sr.sortingOrder = SortingOrder;
            return sr;
        }

        private void LateUpdate()
        {
            PlayerCombat thrower = Aiming();
            _root.gameObject.SetActive(thrower != null);
            if (thrower == null)
                return;
            Vector2 at = thrower.StickAt(0f);
            bool flying = true;
            for (int i = 0; i < _dots.Length; i++)
            {
                if (flying)
                {
                    Vector2 next = thrower.StickAt((i + 1) * DotEvery);
                    flying = !Hits(at, ref next);
                    at = next;
                    _dots[i].transform.position = at;
                }
                _dots[i].enabled = flying;
            }
            _ring.transform.position = at;
        }

        private static PlayerCombat Aiming()
        {
            RunController run = RunController.Current;
            if (run != null)
                foreach (RunController.Player player in run.Players)
                    if (player.Combat != null && player.Combat.Aiming)
                        return player.Combat;
            return null;
        }

        // A block stops the stick (it goes off on touching one, supports included), and so does
        // the ground; players, pickups and ladders don't.
        private bool Hits(Vector2 from, ref Vector2 to)
        {
            Vector2 way = to - from;
            int count = Physics2D.CircleCast(from, StickRadius, way, new ContactFilter2D { useTriggers = true }, _hits, way.magnitude);
            for (int i = 0; i < count; i++) // nearest first
            {
                Collider2D other = _hits[i].collider;
                bool stops = other.GetComponentInParent<BuildingBlock>() != null
                    || (!other.isTrigger && other.GetComponentInParent<PlayerCombat>() == null);
                if (!stops)
                    continue;
                to = _hits[i].centroid;
                return true;
            }
            return false;
        }
    }
}
