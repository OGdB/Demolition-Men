using NUnit.Framework;
using UnityEngine;

namespace Demolition.Tests
{
    public class PhonePoseTests
    {
        [TestCase(0f, -1f, 0f, 0f, TestName = "Sideways")]
        [TestCase(0f, 1f, 0f, 0f, TestName = "Sideways, before the screen flips over")]
        [TestCase(0.4f, -0.8f, -0.4f, 0f, TestName = "Sideways, held a bit askew")]
        [TestCase(0.05f, 0.02f, -1f, 0f, TestName = "Flat on a table")]
        [TestCase(0f, 0f, 0f, 0f, TestName = "No reading yet")]
        [TestCase(1f, 0f, 0f, 90f, TestName = "Upright, down is the screen's right")]
        [TestCase(-1f, 0f, 0f, -90f, TestName = "Upright, down is the screen's left")]
        [TestCase(0.6f, 0.1f, -0.8f, 90f, TestName = "Upright, leaning back in the hand")]
        public void Turn_IsZeroUnlessThePhoneIsUpright(float x, float y, float z, float turn) =>
            Assert.AreEqual(turn, PhonePose.Turn(new Vector3(x, y, z)));
    }
}
