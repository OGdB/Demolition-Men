using Demolition.Meta;
using NUnit.Framework;
using UnityEngine;

namespace Demolition.Tests
{
    /// <summary>The feedback form's report: what goes out, and only when there is something to say.</summary>
    public class FeedbackTests
    {
        private static FeedbackReport Make(int mood, string text, string level = "town-01", string device = "samsung SM-A515F") =>
            Feedback.Make(mood, text, Feedback.Results, level, "1.0.3", "android", device);

        [Test]
        public void AReport_IsTheseFieldsOnly_AsTheRelayTakesThem()
        {
            // server/relay's FeedbackTests posts this same text.
            Assert.AreEqual(@"{""v"":""1.0.3"",""p"":""android"",""device"":""samsung SM-A515F"",""where"":""results"",""level"":""town-01"",""mood"":1,""text"":""The crane is great""}",
                JsonUtility.ToJson(Make(1, "The crane is great")));
        }

        [Test]
        public void AMood_OrSomeText_CanBeSent_NothingCannot()
        {
            Assert.IsTrue(Feedback.CanSend(3, ""));
            Assert.IsTrue(Feedback.CanSend(0, "x"));
            Assert.IsFalse(Feedback.CanSend(0, " \n\t "));
            Assert.IsFalse(Feedback.CanSend(0, null));
            Assert.IsFalse(Feedback.CanSend(Feedback.Moods.Length + 1, ""));
            Assert.IsNull(Make(0, "   "));
            Assert.AreEqual(0, Make(0, "hi").mood);
            Assert.AreEqual("", Make(2, null).text);
        }

        [Test]
        public void TheText_IsOneLine_CutToTheCap()
        {
            Assert.AreEqual("too hard at level 3", Make(0, "  too hard\r\n\n at\tlevel 3\u0000 ").text);
            Assert.AreEqual(Feedback.MaxText, Make(0, new string('x', 900)).text.Length);
            // An emoji across the cap goes whole, never half.
            string cut = Make(0, new string('x', Feedback.MaxText - 1) + "\U0001F4A5").text;
            Assert.AreEqual(Feedback.MaxText - 1, cut.Length);
            Assert.IsFalse(char.IsHighSurrogate(cut[cut.Length - 1]));
        }

        [Test]
        public void TheDeviceAndLevel_AreAsTheRelayTakesThem()
        {
            FeedbackReport report = Make(1, "", "My Level\n" + new string('z', 90), "Box\nModel" + new string('z', 90));
            Assert.AreEqual(Feedback.MaxDevice, report.device.Length);
            StringAssert.DoesNotContain("\n", report.device);
            Assert.AreEqual("MyLevel" + new string('z', Feedback.MaxLevel - 7), report.level);
            Assert.AreEqual("daily-20261219", Make(1, "", "daily-20261219").level);
            Assert.AreEqual("", Make(1, "", null).level);
        }
    }
}
