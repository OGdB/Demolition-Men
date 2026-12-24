using System.Collections;
using Demolition.Levels;
using Demolition.Run;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Demolition.Meta
{
    /// <summary>
    /// The feedback form, over whatever opened it: a mood (<see cref="Feedback.Moods"/>), a few lines of
    /// text, SEND. It goes to our own server (<see cref="GameConfig.feedbackUrl"/>, the relay's /feedback)
    /// with the game's version, platform, device model, the button that opened it and the run's level;
    /// nothing that names the player. A mood alone can be sent, so a gamepad with no keyboard can say
    /// something too. Back (Esc / B) closes it, except while the text is being typed (Esc is the field's).
    /// <see cref="Corner"/> puts the way in on a screen, only while <see cref="Available"/>.
    /// </summary>
    public sealed class FeedbackView : MonoBehaviour
    {
        private const float ThanksSeconds = 1.4f;
        private static readonly Color Picked = new Color(0.85f, 0.6f, 0.15f);

        private string _where;
        private int _mood;
        private bool _sending;
        private int _typedFrame = -1;
        private TMP_InputField _field;
        private Button _send;
        private TextMeshProUGUI _status;
        private readonly Button[] _moods = new Button[3];
        private GameObject _previousSelection;
        private System.Action _unblock;

        public static bool IsOpen { get; private set; }

        /// <summary>A feedback server is set (empty: no buttons anywhere).</summary>
        public static bool Available => GameConfig.Instance != null && !string.IsNullOrEmpty(GameConfig.Instance.feedbackUrl);

        /// <param name="where">Which button: <see cref="Feedback.Settings"/>, <see cref="Feedback.Levels"/> or <see cref="Feedback.Results"/>.</param>
        public static void Open(Transform parent, string where)
        {
            if (IsOpen)
                return;
            var go = new GameObject("Feedback");
            go.transform.SetParent(parent, false);
            go.AddComponent<FeedbackView>()._where = where;
        }

        /// <summary>A FEEDBACK button in the top left corner of <paramref name="safeArea"/>, opening the form under
        /// <paramref name="owner"/>; none while feedback is off.</summary>
        public static void Corner(RectTransform safeArea, Transform owner, string where)
        {
            if (Available)
                UiFactory.Button(safeArea, "FEEDBACK", new Vector2(0f, 1f), new Vector2(24f, -44f), new Vector2(230f, 70f),
                    () => Open(owner, where));
        }

        private void Start()
        {
            IsOpen = true;
            _previousSelection = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            Build();
        }

        private void OnDestroy()
        {
            IsOpen = false;
            _unblock?.Invoke();
            if (_previousSelection != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_previousSelection);
        }

        private void Update()
        {
            if (_field.isFocused)
                _typedFrame = Time.frameCount;
            if (Time.frameCount - _typedFrame <= 1)
                return; // Esc leaves the field first
            bool back = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
            foreach (Gamepad pad in Gamepad.all)
                back |= pad.buttonEast.wasPressedThisFrame;
            if (back)
                Close();
        }

        private void Close() => Destroy(gameObject);

        private void Build()
        {
            Canvas canvas = UiFactory.Canvas(transform, "FeedbackCanvas", 50);
            _unblock = UiFactory.Modal(canvas);
            var root = (RectTransform)canvas.transform;
            UiFactory.Backdrop(root, new Color(0f, 0f, 0f, 0.7f));
            var centre = new Vector2(0.5f, 0.5f);
            UiFactory.TitledPanel(root, new Vector2(0f, -10f), new Vector2(1300f, 820f), "FEEDBACK", 80f);

            TextMeshProUGUI ask = UiFactory.Text(root, "Ask", centre, new Vector2(0f, 250f), 36f, TextAlignmentOptions.Center, new Vector2(1180f, 60f));
            ask.text = "HOW'S THE GAME? WHAT'S FUN, WHAT BROKE, WHAT'S MISSING?";
            ask.enableAutoSizing = true;
            ask.fontSizeMin = 24f;
            ask.fontSizeMax = 36f;

            for (int i = 0; i < _moods.Length; i++)
            {
                int mood = i + 1;
                _moods[i] = UiFactory.Button(root, Feedback.Moods[i], centre, new Vector2((i - 1) * 390f, 150f), new Vector2(360f, 90f), () =>
                {
                    _mood = _mood == mood ? 0 : mood; // again takes it back
                    Refresh();
                });
            }

            _field = UiFactory.InputField(root, "Text", centre, new Vector2(0f, -60f), new Vector2(1180f, 240f), 34f, Feedback.MaxText);
            _field.lineType = TMP_InputField.LineType.MultiLineSubmit; // wraps; Enter leaves the field
            _field.restoreOriginalTextOnEscape = false;
            foreach (TextMeshProUGUI text in new[] { (TextMeshProUGUI)_field.textComponent, (TextMeshProUGUI)_field.placeholder })
            {
                text.alignment = TextAlignmentOptions.TopLeft;
                text.textWrappingMode = TextWrappingModes.Normal;
            }
            ((TextMeshProUGUI)_field.placeholder).text = "TYPE HERE (OPTIONAL)";
            _field.onValueChanged.AddListener(_ => Refresh());

            _status = UiFactory.Text(root, "Status", centre, new Vector2(0f, -215f), 26f, TextAlignmentOptions.Center, new Vector2(1180f, 40f));
            _status.color = new Color(0.75f, 0.75f, 0.78f);
            _status.enableAutoSizing = true;
            _status.fontSizeMin = 18f;
            _status.fontSizeMax = 26f;

            UiFactory.Button(root, "CANCEL", centre, new Vector2(-200f, -310f), new Vector2(360f, 90f), Close);
            _send = UiFactory.Button(root, "SEND", centre, new Vector2(200f, -310f), new Vector2(360f, 90f), Send);
            Refresh();
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(_moods[0].gameObject);
        }

        private void Refresh()
        {
            for (int i = 0; i < _moods.Length; i++)
            {
                ColorBlock colors = _moods[i].colors;
                colors.normalColor = i + 1 == _mood ? Picked : UiFactory.Steel;
                _moods[i].colors = colors;
            }
            _send.interactable = !_sending && Feedback.CanSend(_mood, _field.text);
            if (!_sending)
                _status.text = "SENT WITH THE GAME'S VERSION AND YOUR DEVICE'S MODEL. NO NAME, NO ID.";
        }

        private void Send()
        {
            RunController run = RunController.Current;
            FeedbackReport report = Feedback.Make(_mood, _field.text, _where, run != null ? run.LevelId : "",
                Application.version, CounterSender.PlatformName, SystemInfo.deviceModel);
            if (report == null || !Available)
                return;
            _sending = true;
            Refresh();
            _status.text = "SENDING...";
            CounterSender.Send(GameConfig.Instance.feedbackUrl, JsonUtility.ToJson(report), Sent);
        }

        private void Sent(bool taken)
        {
            if (this == null)
                return; // closed while it was on its way
            if (!taken)
            {
                _sending = false;
                Refresh();
                _status.text = "COULDN'T SEND IT. CHECK THE CONNECTION AND TRY AGAIN.";
                return;
            }
            _status.text = "THANKS! WE READ EVERY ONE.";
            _status.color = UiFactory.Gold;
            StartCoroutine(CloseAfterThanks());
        }

        private IEnumerator CloseAfterThanks()
        {
            yield return new WaitForSecondsRealtime(ThanksSeconds); // the pause menu stops the clock
            Close();
        }
    }
}
