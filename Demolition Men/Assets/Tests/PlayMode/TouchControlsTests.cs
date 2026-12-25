#if UNITY_EDITOR
using System.Collections;
using System.IO;
using Demolition.Levels;
using Demolition.Meta;
using Demolition.Run;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Demolition.Tests
{
    /// <summary>
    /// The phone's controls under real fingers (touches on a touchscreen device, through the UI):
    /// the stick runs and jumps while the other thumb hits, a swipe aims and throws TNT, ACTION is
    /// there once the meter is full. Played in the Tutorial, silent, about a minute.
    /// Set DEMOLITION_FILM to a folder to keep every frame there (30 a second, 1600x720, a disc
    /// under each finger), one folder per test; that needs the Game view, so not -batchmode.
    /// </summary>
    public class TouchControlsTests
    {
        private const int Fps = 30;
        private const int Thumb = 1, Other = 2; // touch ids

        private readonly Image[] _discs = new Image[3];
        private Touchscreen _screen;
        private RunController.Player _player;
        private Vector2 _stick; // its middle, in pixels
        private float _throw;   // how far it goes, in pixels
        private InputSettings.BackgroundBehavior _background;
        private InputSettings.EditorInputBehaviorInPlayMode _editorInput;

        private float X => _player.Transform.position.x;

        [SetUp]
        public void SetUp()
        {
            Profile.UseTemporary();
            Profile.Data.settings.touchControls = (int)TouchControlsMode.On;
            Profile.Data.settings.masterVolume = 0f;
            // The fingers count whichever window has the focus.
            _background = InputSystem.settings.backgroundBehavior;
            _editorInput = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            _screen = InputSystem.AddDevice<Touchscreen>();
            Session.Clear();
            Session.Join(_screen);
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureFramerate = 0;
            if (RunController.Current != null)
                RunController.Current.StopAllCoroutines(); // the film
            Session.Clear();
            InputSystem.RemoveDevice(_screen);
            InputSystem.settings.backgroundBehavior = _background;
            InputSystem.settings.editorInputBehaviorInPlayMode = _editorInput;
            Profile.UseDisk();
            AppBootstrap.Apply();
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TheStickRunsAndJumps_WhileTheOtherThumbHits()
        {
            yield return Play("1-stick");
            Assert.IsNull(GameObject.Find("Buttons/ACTION"), "no ACTION before its meter is full");

            Finger(Thumb, TouchPhase.Began, _stick);
            yield return null;
            float up = 0f, still = 0f, top = 0f;
            for (float t = 0f; t < 25f && X < 22f; t += Time.deltaTime)
            {
                bool grounded = _player.Motor.IsGrounded;
                still = grounded && Mathf.Abs(_player.Transform.GetComponent<Rigidbody2D>().linearVelocity.x) < 0.5f ? still + Time.deltaTime : 0f;
                up -= Time.deltaTime;
                if (up < -0.2f && grounded && (still > 0.2f || (X > 12.8f && X < 14.4f))) // a step in the way, or the pit ahead
                    up = 0.35f;
                Push(up > 0f ? new Vector2(0.6f, 0.8f) : Vector2.right);
                top = Mathf.Max(top, _player.Transform.position.y);
                yield return null;
            }
            Assert.Greater(top, 2.5f, "pushed up, the stick jumps");
            Assert.GreaterOrEqual(X, 22f, "over the step and the spike pit");

            RunController run = RunController.Current;
            float before = run.DestroyedFraction;
            Finger(Other, TouchPhase.Began, Middle("Buttons/HIT"));
            yield return TutorialGateTests.Until(() => run.DestroyedFraction > before, 8f);
            Assert.Greater(run.DestroyedFraction, before, "HIT under one thumb, the stick under the other");
            yield return new WaitForSeconds(2f);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator ASwipeThrowsTheTntWhereItPoints_AndOpensTheGate()
        {
            yield return Play("2-tnt", GateKey.Dynamite, 5.5f);
            TutorialGate gate = TutorialGateTests.Gate(GateKey.Dynamite);
            float side = TutorialGate.FirstX;
            _player.Combat.DynamiteCount = 1;
            yield return new WaitForSeconds(2.5f); // the finger that shows how

            // The only stick, the wrong way.
            var middle = new Vector2(Screen.width * 0.68f, Screen.height * 0.5f);
            yield return Swipe(middle, new Vector2(-0.95f, 0.3f));
            Assert.AreEqual(0, _player.Combat.DynamiteCount, "thrown");
            yield return TutorialGateTests.Until(() => _player.Combat.DynamiteCount > 0, 10f);
            Assert.Greater(_player.Combat.DynamiteCount, 0, "another crate came down");
            Assert.IsTrue(gate != null, "a blast elsewhere doesn't open it");
            yield return new WaitForSeconds(1.5f);

            yield return Swipe(new Vector2(Screen.width * 0.55f, Screen.height * 0.45f), new Vector2(0.87f, 0.5f));
            yield return TutorialGateTests.Until(() => gate == null, 5f);
            Assert.IsTrue(gate == null, "TNT opens it");
            yield return WalkPast(side);
        }

        [UnityTest, Timeout(600000)]
        public IEnumerator TheActionButtonOpensItsGate()
        {
            yield return Play("3-action", GateKey.Action, 5f);
            TutorialGate gate = TutorialGateTests.Gate(GateKey.Action);
            float side = TutorialGate.FirstX;
            yield return new WaitForSeconds(2f);
            Assert.IsNotNull(GameObject.Find("Buttons/ACTION"), "its meter is full");

            Vector2 button = Middle("Buttons/ACTION");
            Finger(Other, TouchPhase.Began, button);
            yield return new WaitForSeconds(0.15f);
            Finger(Other, TouchPhase.Ended, button);
            yield return TutorialGateTests.Until(() => gate == null, 6f);
            Assert.IsTrue(gate == null, "the action opens it");
            yield return new WaitForSeconds(0.5f);
            yield return WalkPast(side);
        }

        private IEnumerator Play(string film, GateKey? before = null, float distance = 0f)
        {
            string folder = System.Environment.GetEnvironmentVariable("DEMOLITION_FILM");
            if (!string.IsNullOrEmpty(folder))
            {
                // By name: tools/unity-check has an older UnityEditor.dll without it.
                System.Type.GetType("UnityEditor.PlayModeWindow, UnityEditor.CoreModule")
                    ?.GetMethod("SetCustomRenderingResolution")?.Invoke(null, new object[] { 1600u, 720u, "Phone 20:9" });
                Time.captureFramerate = Fps;
            }
            SceneManager.LoadScene(GameConfig.Instance.tutorialScene);
            yield return null;
            yield return null;
            RunController run = RunController.Current;
            yield return TutorialGateTests.Until(() => run.State.Phase == RunPhase.Playing, 10f);
            _player = run.Players[0];
            if (before != null)
            {
                if (before == GateKey.Action)
                    Object.Destroy(TutorialGateTests.Gate(GateKey.Dynamite).gameObject);
                yield return null;
                _player.Transform.position = new Vector3(TutorialGate.FirstX - distance, 0.1f, 0f);
                yield return new WaitForSeconds(1.5f); // the camera follows
            }

            Canvas canvas = UiFactory.Canvas(run.transform, "Fingers", 100);
            for (int id = Thumb; id <= Other; id++)
            {
                _discs[id] = UiFactory.Image(canvas.transform, "Finger", Vector2.zero, Vector2.zero, Vector2.one * 90f, new Color(0.3f, 0.8f, 1f, 0.8f));
                _discs[id].rectTransform.pivot = Vector2.one * 0.5f;
                _discs[id].sprite = PrimitiveSprite.Disc();
                _discs[id].enabled = false;
            }
            var stick = (RectTransform)GameObject.Find("StickZone/Base").transform;
            _stick = stick.position;
            _throw = stick.rect.width * 0.5f * stick.lossyScale.x;
            if (!string.IsNullOrEmpty(folder))
                run.StartCoroutine(Film(Path.Combine(folder, film)));
        }

        private static IEnumerator Film(string folder)
        {
            Directory.CreateDirectory(folder);
            var drawn = new WaitForEndOfFrame();
            for (int i = 0; ; i++)
            {
                yield return drawn;
                Texture2D frame = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder, $"{i:00000}.jpg"), frame.EncodeToJPG(92));
                Object.Destroy(frame);
            }
        }

        private void Finger(int id, TouchPhase phase, Vector2 at)
        {
            InputSystem.QueueStateEvent(_screen, new TouchState { touchId = id, phase = phase, position = at });
            _discs[id].enabled = phase != TouchPhase.Ended;
            _discs[id].rectTransform.position = at;
        }

        private void Push(Vector2 way) => Finger(Thumb, TouchPhase.Moved, _stick + way * _throw);

        // Slowly out, held so the arc shows, and let go.
        private IEnumerator Swipe(Vector2 from, Vector2 way)
        {
            Vector2 to = from + way * (Screen.height * 0.3f);
            Finger(Other, TouchPhase.Began, from);
            yield return null;
            for (float t = 0f; t < 1.4f; t += Time.deltaTime)
            {
                Finger(Other, TouchPhase.Moved, Vector2.Lerp(from, to, t / 0.6f));
                yield return null;
            }
            Assert.IsTrue(_player.Combat.Aiming, "the arc shows where it goes");
            Finger(Other, TouchPhase.Ended, to);
            yield return null;
            yield return null;
        }

        private IEnumerator WalkPast(float side)
        {
            Finger(Thumb, TouchPhase.Began, _stick);
            yield return null;
            Push(Vector2.right);
            yield return TutorialGateTests.Until(() => X > side + TutorialGate.Width, 8f);
            Assert.Greater(X, side + TutorialGate.Width, "the street is free");
            Finger(Thumb, TouchPhase.Ended, _stick);
            yield return new WaitForSeconds(0.5f);
        }

        private static Vector2 Middle(string control) => GameObject.Find(control).transform.position;
    }
}
#endif
