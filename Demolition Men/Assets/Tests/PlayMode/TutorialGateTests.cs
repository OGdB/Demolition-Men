using System.Collections;
using Demolition.Levels;
using Demolition.Meta;
using Demolition.Run;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Demolition.Tests
{
    /// <summary>
    /// The Tutorial's gates: nobody walks past one without doing its lesson, and nobody is stuck
    /// there after throwing every stick the wrong way or firing the action too early. Half a minute.
    /// </summary>
    public class TutorialGateTests
    {
        private Gamepad _pad; // one player, whatever is on the machine
        private RunController.Player _player;
        private ScriptedInputSource _hands;

        [SetUp]
        public void SetUp()
        {
            Profile.UseTemporary();
            _pad = InputSystem.AddDevice<Gamepad>();
            Session.Clear();
            Session.Join(_pad);
        }

        [TearDown]
        public void TearDown()
        {
            Session.Clear();
            InputSystem.RemoveDevice(_pad);
            Profile.UseDisk();
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator TheTntGate_OpensForTntOnly_AndNeverRunsOut()
        {
            yield return Play();
            TutorialGate gate = Gate(GateKey.Dynamite);
            float side = TutorialGate.FirstX;
            _player.Transform.position = new Vector3(side - 5f, 0.1f, 0f);
            _player.Combat.DynamiteCount = 1;

            _hands.Next.DynamitePressed = true; // the only stick, the wrong way
            _hands.Next.Aim = Vector2.left;
            yield return null;
            yield return null;
            _hands.Next.Aim = Vector2.zero;
            Assert.AreEqual(0, _player.Combat.DynamiteCount, "thrown");
            _player.Health.TakeDamage(20f);

            yield return Until(() => _player.Combat.DynamiteCount > 0, 10f);
            Assert.Greater(_player.Combat.DynamiteCount, 0, "another crate came down");
            Assert.AreEqual(_player.Health.Max, _player.Health.Current, 0.01f, "and the health back");
            Assert.IsTrue(gate != null, "a blast elsewhere doesn't open it");

            _hands.Next.Move = Vector2.right;
            _hands.Next.AttackHeld = true;
            yield return new WaitForSeconds(4f);
            Assert.IsTrue(gate != null, "fists don't open it");
            Assert.Less(_player.Transform.position.x, side, "nobody walks past");
            Assert.AreEqual(PlayerStatus.Alive, RunController.Current.State.Status(0), "the edge waits");

            _hands.Next.AttackHeld = false;
            _hands.Next.DynamitePressed = true;
            yield return Until(() => gate == null, 5f);
            Assert.IsTrue(gate == null, "TNT opens it");
            yield return Until(() => _player.Transform.position.x > side + TutorialGate.Width, 5f);
            Assert.Greater(_player.Transform.position.x, side + TutorialGate.Width, "and the street is free");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator TheActionGate_OpensForAnActionOnly_AndTheMeterComesBack()
        {
            yield return Play();
            Object.Destroy(Gate(GateKey.Dynamite).gameObject);
            yield return null;
            TutorialGate gate = Gate(GateKey.Action);
            float side = TutorialGate.FirstX;
            _player.Transform.position = new Vector3(side - 2f, 0.1f, 0f);
            _player.Action.Meter.Empty(); // fired before it counted

            _hands.Next.Move = Vector2.right;
            yield return new WaitForSeconds(2f);
            Assert.IsTrue(gate != null);
            Assert.Less(_player.Transform.position.x, side, "nobody walks past");
            Assert.IsTrue(_player.Action.Meter.Full, "full again");

            _hands.Next.ActionPressed = true;
            yield return Until(() => gate == null, 6f);
            Assert.IsTrue(gate == null, "the action opens it");
            yield return Until(() => _player.Transform.position.x > side + TutorialGate.Width, 8f);
            Assert.Greater(_player.Transform.position.x, side + TutorialGate.Width, "and the street is free");
        }

        private IEnumerator Play()
        {
            SceneManager.LoadScene(GameConfig.Instance.tutorialScene);
            yield return null;
            yield return null;
            RunController run = RunController.Current;
            yield return Until(() => run.State.Phase == RunPhase.Playing, 10f);
            _player = run.Players[0];
            _hands = new ScriptedInputSource();
            _player.Input.Source = _hands;
        }

        internal static TutorialGate Gate(GateKey key)
        {
            foreach (TutorialGate gate in Object.FindObjectsByType<TutorialGate>(FindObjectsSortMode.None))
                if (gate.Key == key)
                    return gate;
            return null;
        }

        internal static IEnumerator Until(System.Func<bool> done, float seconds)
        {
            for (float t = 0f; t < seconds && !done(); t += Time.deltaTime)
                yield return null;
        }
    }
}
