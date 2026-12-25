using System.Collections.Generic;
using UnityEngine;

namespace Demolition.Run
{
    /// <summary>
    /// Where a tutorial hint's stretch of the level starts, on the ground. Its sign travels
    /// with the front player from here to the next marker and then stays standing there
    /// (<see cref="TutorialTrail"/>, drawn by <see cref="TutorialSigns"/>).
    /// </summary>
    public sealed class TutorialPrompt : MonoBehaviour
    {
        private static readonly List<TutorialPrompt> _all = new List<TutorialPrompt>();

        [Tooltip("First line: the sign's heading. {MOVE} {JUMP} {HIT} {TNT} {ACTION} {SWAP} become the buttons of the devices in use.")]
        [TextArea(2, 5)] [SerializeField] private string message;
        [Tooltip("Another line for a player on a touchscreen, whose controls take more telling.")]
        [TextArea(1, 3)] [SerializeField] private string touchMessage;
        [Tooltip("Players passing this marker get a full action meter (the stretch about actions).")]
        [SerializeField] private bool chargesAction;

        public static IReadOnlyList<TutorialPrompt> All => _all;
        public string Message => message;
        public string TouchMessage => touchMessage;
        public bool ChargesAction => chargesAction;
        public Vector2 Position => transform.position;

        private void OnEnable() => _all.Add(this);
        private void OnDisable() => _all.Remove(this);
    }
}
