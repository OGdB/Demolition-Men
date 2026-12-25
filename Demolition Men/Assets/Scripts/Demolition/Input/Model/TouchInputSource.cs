namespace Demolition
{
    /// <summary>
    /// Input written by the on-screen touch controls (<see cref="TouchControls"/>) and read
    /// by the player they drive. Presses are queued, so a tap shorter than a frame still
    /// counts.
    /// </summary>
    public sealed class TouchInputSource : IPlayerInputSource
    {
        /// <summary>The one set of on-screen controls (a phone has one touch player).</summary>
        public static readonly TouchInputSource Shared = new TouchInputSource();

        /// <summary>The stick this far up jumps, and lets go of the jump back under the second:
        /// running with the thumb a little high doesn't. The first is what takes hold of a ladder
        /// (PlayerMotor.GrabAt), so in reach of one pushing up only ever climbs.</summary>
        public const float JumpAt = 0.6f, JumpEndsAt = 0.4f;
        /// <summary>Sideways less than this is a crooked push up. From there it runs, at full speed from
        /// two thirds of the way, so a jump at an angle goes as far as one with a button did.</summary>
        private const float SideDeadZone = 0.25f, SideGain = 1.5f;

        private bool _jumpHeld, _jumpPressed, _jumpReleased, _attackHeld, _dynamitePressed, _actionPressed;
        private float _zoom;
        private UnityEngine.Vector2 _thrown;

        public InputStyle Style => InputStyle.Touch;

        public UnityEngine.Vector2 Move { get; private set; }

        /// <summary>The way the finger swipes, aiming the TNT; zero for none, or taken back.</summary>
        public UnityEngine.Vector2 Aim { get; set; }

        /// <summary>The thumbstick, up to 1 away from its middle: sideways runs, up jumps and climbs.</summary>
        public void Steer(UnityEngine.Vector2 stick)
        {
            SetJump(stick.y > (_jumpHeld ? JumpEndsAt : JumpAt));
            float side = System.Math.Abs(stick.x) < SideDeadZone ? 0f : UnityEngine.Mathf.Clamp(stick.x * SideGain, -1f, 1f);
            Move = new UnityEngine.Vector2(side, stick.y);
        }

        private void SetJump(bool held)
        {
            if (held && !_jumpHeld) _jumpPressed = true;
            if (!held && _jumpHeld) _jumpReleased = true;
            _jumpHeld = held;
        }

        public void SetAttack(bool held) => _attackHeld = held;
        /// <summary>The swipe let go: throw where it aimed, if it still did.</summary>
        public void Throw()
        {
            if (Aim == UnityEngine.Vector2.zero)
                return;
            _dynamitePressed = true;
            _thrown = Aim;
            Aim = UnityEngine.Vector2.zero;
        }

        public void PressAction() => _actionPressed = true;
        /// <summary>Pinch: zoom steps, added up until the next read.</summary>
        public void AddZoom(float steps) => _zoom += steps;

        /// <summary>Let go of everything (controls hidden, scene change).</summary>
        public void Release()
        {
            Aim = UnityEngine.Vector2.zero;
            Steer(UnityEngine.Vector2.zero);
            _attackHeld = false;
            _zoom = 0f;
        }

        public PlayerInputFrame Read()
        {
            var frame = new PlayerInputFrame
            {
                Move = Move,
                JumpPressed = _jumpPressed,
                JumpHeld = _jumpHeld || _jumpPressed,
                JumpReleased = _jumpReleased,
                AttackHeld = _attackHeld,
                DynamitePressed = _dynamitePressed,
                Aim = _dynamitePressed ? _thrown : Aim,
                ActionPressed = _actionPressed,
                Zoom = _zoom,
            };
            _jumpPressed = _jumpReleased = _dynamitePressed = _actionPressed = false;
            _zoom = 0f;
            return frame;
        }
    }
}
