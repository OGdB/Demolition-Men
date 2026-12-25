using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Demolition
{
    /// <summary>Fingers on the screen away from the touch controls. One swiping throws TNT the way
    /// it went: it aims for as long as it stays down, and back where it started it throws nothing.
    /// Two pinching zoom the camera, following the fingers (apart: closer). Writes
    /// <see cref="TouchInputSource"/>'s aim and zoom steps.</summary>
    public sealed class TouchGestures : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        /// <summary>A finger that moved less than this share of the screen's height is a tap, not a swipe.</summary>
        private const float SwipeShare = 0.07f;

        private readonly Dictionary<int, Vector2> _fingers = new Dictionary<int, Vector2>();
        private TouchInputSource _source;
        private float _spread; // between the two fingers as last seen, 0 with fewer than two
        private bool _swiping; // one finger, alone since it went down
        private Vector2 _swipeFrom;

        public void Configure(TouchInputSource source) => _source = source;

        public void OnPointerDown(PointerEventData e)
        {
            if (_fingers.Count >= 2)
                return;
            _fingers[e.pointerId] = e.position;
            _spread = Spread();
            _swiping = _fingers.Count == 1;
            _swipeFrom = e.position;
            _source.Aim = Vector2.zero;
        }

        public void OnDrag(PointerEventData e)
        {
            if (!_fingers.ContainsKey(e.pointerId))
                return;
            _fingers[e.pointerId] = e.position;
            if (_swiping)
            {
                Vector2 swipe = e.position - _swipeFrom;
                _source.Aim = swipe.magnitude < SwipeShare * Screen.height ? Vector2.zero : swipe.normalized;
                return;
            }
            float spread = Spread();
            if (_spread > 1f && spread > 1f)
                _source.AddZoom(Mathf.Log(_spread / spread) / Mathf.Log(PlayerInputFrame.ZoomStep));
            _spread = spread;
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!_fingers.Remove(e.pointerId))
                return;
            _spread = Spread();
            if (_swiping)
                _source.Throw();
            _swiping = false;
        }

        private void OnDisable()
        {
            _fingers.Clear();
            _spread = 0f;
            _swiping = false;
            if (_source != null)
                _source.Aim = Vector2.zero;
        }

        private float Spread()
        {
            if (_fingers.Count < 2)
                return 0f;
            Vector2 first = default;
            bool any = false;
            foreach (Vector2 finger in _fingers.Values)
            {
                if (any)
                    return Vector2.Distance(first, finger);
                first = finger;
                any = true;
            }
            return 0f;
        }
    }
}
