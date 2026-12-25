using Demolition.Run;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Demolition
{
    /// <summary>
    /// On-screen controls for phones and tablets, built in code: a floating stick on the
    /// left half that runs, jumps and climbs, HIT under the right thumb with ACTION above it once
    /// its meter is full, and a pause button. Anywhere else one finger swipes to throw TNT and two
    /// pinch-zoom the camera (<see cref="TouchGestures"/>). Nothing switches weapons: the last one
    /// picked up is in hand. Shown
    /// only when <see cref="Platform.IsTouch"/>; hidden while paused or after the run.
    /// Drives <see cref="TouchInputSource.Shared"/>.
    /// </summary>
    public sealed class TouchControls : MonoBehaviour
    {
        private const float StickRadius = 120f;
        // The tutorial's finger: right of the middle, clear of the stick's half and of HIT.
        private const float SwipeSeconds = 1.6f;
        private static readonly Vector2 SwipeFrom = new Vector2(20f, -60f), SwipeTo = new Vector2(320f, -10f);
        private static readonly Vector2 PauseCorner = new Vector2(-16f, -16f);

        /// <summary>Button size multiplier and opacity, from the settings.</summary>
        public static float Scale = 1f;
        public static float Opacity = 0.55f;

        private GameObject _root;
        private RectTransform _scaled;
        private CanvasGroup _group;
        private RectTransform _pause;
        private GameObject _action;
        private CanvasGroup _actionGroup;
        private bool _pulsing;
        private RectTransform _swipe;
        private CanvasGroup _swipeGroup;
        private RunHud _hud;

        private void Start()
        {
            _hud = GetComponent<RunHud>();
            Meta.Profile.SettingsChanged += OnSettingsChanged;
            if (Platform.IsTouch)
                Build();
        }

        private void OnDestroy()
        {
            Meta.Profile.SettingsChanged -= OnSettingsChanged;
            TouchInputSource.Shared.Release();
        }

        // TOUCH CONTROLS changed in the pause menu: show or remove them right away.
        private void OnSettingsChanged()
        {
            if (Platform.IsTouch && _root == null)
            {
                Build();
            }
            else if (!Platform.IsTouch && _root != null)
            {
                Destroy(_root);
                _root = null;
                TouchInputSource.Shared.Release();
            }
        }

        private void LateUpdate()
        {
            if (_root == null)
                return;
            RunController run = RunController.Current;
            bool show = !PauseController.MenuOpen && (run == null || run.State == null || !run.State.IsOver);
            if (_root.activeSelf != show)
                _root.SetActive(show);
            _group.alpha = Opacity;
            _actionGroup.alpha = Mathf.Max(Opacity, 0.9f); // there only when it counts, so plain to see
            _scaled.localScale = Vector3.one * Scale;
            // In co-op P2's panel holds the top-right corner: pause sits under it.
            float below = _hud != null ? _hud.TopRightDepth / _pause.parent.lossyScale.y : 0f;
            _pause.anchoredPosition = PauseCorner + Vector2.down * below;

            RunController.Player player = TouchPlayer(run);
            _action.SetActive(player?.Action != null && player.Action.Meter.Full && !player.Action.Busy);
            ShowLesson(player);
        }

        // At a gate of the tutorial: a finger showing the swipe until the player's own is down, or
        // the ACTION button swelling.
        private void ShowLesson(RunController.Player player)
        {
            bool swipe = player != null && TutorialGate.WaitsFor(GateKey.Dynamite)
                && player.Combat.DynamiteCount > 0 && !player.Combat.DynamiteOut && !player.Combat.Aiming;
            _swipe.gameObject.SetActive(swipe);
            if (swipe)
            {
                float t = Mathf.Repeat(Time.unscaledTime / SwipeSeconds, 1f);
                _swipe.anchoredPosition = Vector2.Lerp(SwipeFrom, SwipeTo, Mathf.SmoothStep(0f, 1f, t * 1.5f));
                _swipeGroup.alpha = Mathf.Clamp01(Mathf.Min(t, 1f - t) * 6f);
            }

            bool pulsing = TutorialGate.WaitsFor(GateKey.Action);
            if (pulsing || _pulsing)
                _action.transform.localScale = Vector3.one * (pulsing ? 1f + 0.12f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f)) : 1f);
            _pulsing = pulsing;
        }

        // The touchscreen drives the first of this device's players.
        private static RunController.Player TouchPlayer(RunController run)
        {
            if (run != null)
                foreach (RunController.Player player in run.Players)
                    if (!player.Health.IsProxy)
                        return player;
            return null;
        }

        private void Build()
        {
            TouchInputSource source = TouchInputSource.Shared;
            // 1.25 under the canvas's Expand matching keeps the old size on 20:9 phones and 4:3 tablets.
            Canvas canvas = UiFactory.Canvas(transform, "TouchControls", 15, 1.25f);
            _root = canvas.gameObject;
            _group = _root.AddComponent<CanvasGroup>();
            RectTransform safe = UiFactory.SafeArea(canvas.transform);

            // Everywhere the controls aren't: made first, so they sit on top and keep their touches.
            Image open = UiFactory.Image(safe, "GestureZone", Vector2.zero, Vector2.zero, Vector2.zero, Color.clear);
            open.rectTransform.anchorMax = Vector2.one;
            open.raycastTarget = true;
            open.gameObject.AddComponent<TouchGestures>().Configure(source);
            if (!TryGetComponent<ThrowArc>(out _))
                gameObject.AddComponent<ThrowArc>();

            // Stick zone: the lower-left of the screen.
            Image zone = UiFactory.Image(safe, "StickZone", Vector2.zero, Vector2.zero, Vector2.zero, Color.clear);
            zone.rectTransform.anchorMax = new Vector2(0.45f, 0.75f);
            zone.raycastTarget = true;
            Image stickBase = Disc(zone.transform, "Base", Vector2.zero, new Vector2(240f, 240f), new Color(1f, 1f, 1f, 0.25f));
            stickBase.rectTransform.anchoredPosition = new Vector2(230f, 210f);
            Image knob = Disc(stickBase.transform, "Knob", new Vector2(0.5f, 0.5f), new Vector2(110f, 110f), new Color(1f, 1f, 1f, 0.7f));
            knob.rectTransform.anchoredPosition = Vector2.zero;
            zone.gameObject.AddComponent<TouchStick>().Configure(source, stickBase.rectTransform, knob.rectTransform, StickRadius);

            // In the bottom-right corner, out of the way the player runs; scaled together.
            _scaled = UiFactory.Rect(safe, "Buttons", Vector2.right, Vector2.zero, new Vector2(300f, 480f));
            Button(_scaled, "HIT", new Vector2(-165f, 165f), 240f, new Color(0.62f, 0.66f, 0.72f, 0.8f), held => source.SetAttack(held));
            _action = Button(_scaled, "ACTION", new Vector2(-150f, 385f), 150f, new Color(0.85f, 0.58f, 0.08f, 0.95f),
                held => { if (held) source.PressAction(); });
            _actionGroup = _action.AddComponent<CanvasGroup>();
            _actionGroup.ignoreParentGroups = true;

            Image finger = Disc(safe, "Swipe", new Vector2(0.5f, 0.5f), new Vector2(110f, 110f), new Color(1f, 1f, 1f, 0.85f));
            finger.raycastTarget = false;
            _swipe = finger.rectTransform;
            _swipeGroup = finger.gameObject.AddComponent<CanvasGroup>();
            _swipeGroup.ignoreParentGroups = true; // clear to see, however faint the controls are set
            _swipeGroup.blocksRaycasts = false;
            UiFactory.Text(_swipe, "Label", new Vector2(0.5f, 0f), new Vector2(0f, -34f), 34f, TextAlignmentOptions.Center,
                new Vector2(300f, 44f), outlined: true).text = "SWIPE";
            finger.gameObject.SetActive(false);

            UnityEngine.UI.Button pause = UiFactory.Button(safe, "II", Vector2.one, PauseCorner, new Vector2(96f, 80f),
                () => FindAnyObjectByType<PauseController>()?.SetPaused(true));
            pause.gameObject.name = "Pause";
            _pause = (RectTransform)pause.transform;
        }

        private static GameObject Button(RectTransform parent, string label, Vector2 position, float size, Color color,
            System.Action<bool> changed)
        {
            Image image = Disc(parent, label, Vector2.right, new Vector2(size, size), color);
            image.rectTransform.anchoredPosition = position;
            TextMeshProUGUI text = UiFactory.Text(image.transform, "Label", new Vector2(0.5f, 0.5f), Vector2.zero, size * 0.22f,
                TextAlignmentOptions.Center, new Vector2(size, size), outlined: true);
            text.text = label;
            image.gameObject.AddComponent<TouchButton>().Configure(changed);
            return image.gameObject;
        }

        private static Image Disc(Transform parent, string name, Vector2 anchor, Vector2 size, Color color)
        {
            Image image = UiFactory.Image(parent, name, anchor, Vector2.zero, size, color);
            image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            image.sprite = PrimitiveSprite.Disc();
            image.raycastTarget = true;
            return image;
        }
    }
}
