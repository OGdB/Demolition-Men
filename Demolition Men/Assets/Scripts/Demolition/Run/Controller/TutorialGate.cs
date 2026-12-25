using System;
using System.Collections.Generic;
using Demolition.Actions;
using Demolition.Levels;
using Demolition.Ranked;
using UnityEngine;

namespace Demolition.Run
{
    /// <summary>What opens a <see cref="TutorialGate"/>.</summary>
    public enum GateKey
    {
        Dynamite,
        Action,
    }

    /// <summary>
    /// A steel gate across the tutorial's street that nothing opens but its lesson: TNT going off
    /// against it, or a player firing their action before it. Nobody gets stuck there: whoever
    /// stands before it with no TNT left gets another crate dropped on them (and their health back,
    /// for the sticks that went off beside them), an action's meter is full again after a miss, and
    /// the scrolling edge waits (<see cref="ScrollEdge.HoldX"/>). It stands with the middle of its
    /// foot here; <see cref="TutorialGateView"/> draws it.
    /// </summary>
    public sealed class TutorialGate : MonoBehaviour
    {
        public const float Width = 2f, Height = 5f;
        private const float DropHeight = 5f; // of the crate, over the player's feet
        private const float OverTop = 0.6f;  // a player this close to the gate's side can't come down on top of it

        [SerializeField] private GateKey key = GateKey.Dynamite;
        [Tooltip("Units of street before the gate where its lesson counts and its crates drop: flat ground.")]
        [SerializeField] private float reach = 10f;

        private static readonly List<TutorialGate> _closed = new List<TutorialGate>();
        private static readonly Collider2D[] _touching = new Collider2D[32];

        private BoxCollider2D _wall;
        private Pickup _crate;
        private bool _waiting;

        public GateKey Key => key;
        public event Action Opened;

        /// <summary>The side of the first closed gate, +infinity with none.</summary>
        public static float FirstX
        {
            get
            {
                float x = float.PositiveInfinity;
                foreach (TutorialGate gate in _closed)
                    x = Mathf.Min(x, gate.Side);
                return x;
            }
        }

        /// <summary>A player stands before a closed gate that this opens.</summary>
        public static bool WaitsFor(GateKey key)
        {
            foreach (TutorialGate gate in _closed)
                if (gate.key == key && gate._waiting)
                    return true;
            return false;
        }

        private float Side => transform.position.x - Width * 0.5f;

        private bool Before(Vector2 at) => at.x <= Side && at.x >= Side - reach;

        private void Awake()
        {
            _wall = gameObject.AddComponent<BoxCollider2D>();
            _wall.size = new Vector2(Width, Height);
            _wall.offset = new Vector2(0f, Height * 0.5f);
        }

        private void OnEnable()
        {
            _closed.Add(this);
            Dynamite.Exploded += OnExploded;
            ActionUser.Struck += OnStruck;
        }

        private void OnDisable()
        {
            _closed.Remove(this);
            Dynamite.Exploded -= OnExploded;
            ActionUser.Struck -= OnStruck;
        }

        private void Update()
        {
            RunController run = RunController.Current;
            _waiting = false;
            if (run == null || run.State.Phase != RunPhase.Playing)
                return;
            RunController.Player empty = null;
            bool armed = false;
            for (int i = 0; i < run.Players.Count; i++)
            {
                RunController.Player player = run.Players[i];
                if (run.State.Status(i) != PlayerStatus.Alive || !Before(player.Transform.position))
                    continue;
                _waiting = true;
                if (key == GateKey.Action)
                {
                    if (!player.Action.Busy)
                        player.Action.Meter.Fill();
                }
                else if (player.Combat.DynamiteCount > 0 || player.Combat.DynamiteOut)
                {
                    armed = true;
                }
                else
                {
                    empty = player;
                }
            }
            if (empty != null && !armed && _crate == null)
                Supply(empty);
        }

        private void Supply(RunController.Player player)
        {
            Vector3 at = player.Transform.position;
            at.x = Mathf.Min(at.x, Side - 1f);
            _crate = Instantiate(GameConfig.Instance.pickupPrefab, at + Vector3.up * DropHeight, Quaternion.identity);
            _crate.Configure(PickupKind.Dynamite, 1);
            player.Health.Heal(player.Health.Max);
        }

        // Nobody gets over it either: off a heap of rubble, a partner's head or a blast.
        private void FixedUpdate()
        {
            RunController run = RunController.Current;
            if (run == null)
                return;
            foreach (RunController.Player player in run.Players)
            {
                Vector3 at = player.Transform.position;
                if (at.y < transform.position.y + Height - 1f || at.x < Side - OverTop || at.x > transform.position.x + Width)
                    continue;
                player.Transform.position = new Vector3(Side - OverTop, at.y, at.z);
                Rigidbody2D body = player.Transform.GetComponent<Rigidbody2D>();
                body.linearVelocity = new Vector2(Mathf.Min(0f, body.linearVelocity.x), body.linearVelocity.y);
            }
        }

        private void OnExploded(Vector3 position)
        {
            if (key == GateKey.Dynamite && Vector2.Distance(_wall.ClosestPoint(position), position) <= RankedRules.BlastRadius)
                Open();
        }

        private void OnStruck(ActionUser user)
        {
            if (key == GateKey.Action && Before(user.transform.position))
                Open();
        }

        private void Open()
        {
            // Settled rubble leaning on it would hang in the air.
            Bounds wall = _wall.bounds;
            int count = Physics2D.OverlapBox(wall.center, (Vector2)wall.size + Vector2.one * 0.4f, 0f, ContactFilter2D.noFilter, _touching);
            for (int i = 0; i < count; i++)
            {
                BuildingBlock block = _touching[i].GetComponentInParent<BuildingBlock>();
                if (block != null)
                    block.Shove(Vector2.up * 0.1f);
            }
            _wall.enabled = false;
            enabled = false;
            Opened?.Invoke();
            Destroy(gameObject);
        }
    }
}
