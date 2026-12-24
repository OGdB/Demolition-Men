using System;
using System.Text;

namespace Demolition.Meta
{
    /// <summary>
    /// One player's feedback for our own server (server/relay's /feedback). These fields are all of it,
    /// and the relay's Feedback.cs takes exactly these: no id of the device, the install or the player.
    /// </summary>
    [Serializable]
    public sealed class FeedbackReport
    {
        /// <summary>The game's version (<c>Application.version</c>).</summary>
        public string v;
        /// <summary>What the game runs on: web, android, pc or other.</summary>
        public string p;
        /// <summary>The device's model (<c>SystemInfo.deviceModel</c>), for bugs one kind of phone has.</summary>
        public string device;
        /// <summary>Which button opened the form: <see cref="Feedback.Settings"/>, <see cref="Feedback.Levels"/> or <see cref="Feedback.Results"/>.</summary>
        public string where;
        /// <summary>The level of the run it was sent from (<c>RunController.LevelId</c>), empty outside a run.</summary>
        public string level;
        /// <summary>0 none picked, else one of <see cref="Feedback.Moods"/>, counted from 1.</summary>
        public int mood;
        /// <summary>What the player typed, one paragraph.</summary>
        public string text;
    }

    /// <summary>
    /// What a feedback form may send: a mood, some text, or both. The text is cut to the relay's cap and
    /// put on one line (the relay refuses control characters); the rest is what the game knows anyway.
    /// </summary>
    public static class Feedback
    {
        /// <summary>The relay's caps (server/relay/Relay/Feedback.cs): longer is cut, not refused.</summary>
        public const int MaxText = 500, MaxDevice = 64, MaxLevel = 40;
        public const string Settings = "settings", Levels = "levels", Results = "results";
        /// <summary>The mood buttons, best first; a report's <see cref="FeedbackReport.mood"/> is the index + 1.</summary>
        public static readonly string[] Moods = { "LOVE IT", "IT'S OK", "NOT FOR ME" };

        /// <summary>A mood picked, or something typed.</summary>
        public static bool CanSend(int mood, string text) =>
            (mood >= 1 && mood <= Moods.Length) || OneLine(text, MaxText).Length > 0;

        /// <summary>The report, or null when there is nothing to send.</summary>
        public static FeedbackReport Make(int mood, string text, string where, string level, string version, string platform, string device)
        {
            if (!CanSend(mood, text))
                return null;
            return new FeedbackReport
            {
                v = version, p = platform, device = OneLine(device, MaxDevice), where = where,
                level = LevelId(level), mood = mood >= 1 && mood <= Moods.Length ? mood : 0, text = OneLine(text, MaxText),
            };
        }

        // A level id as the relay takes it: 0-9 A-Z a-z . _ - only (scene names may hold more), cut.
        private static string LevelId(string level)
        {
            var s = new StringBuilder();
            foreach (char c in level ?? string.Empty)
                if (s.Length < MaxLevel && ((c >= '0' && c <= '9') || (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || c == '.' || c == '_' || c == '-'))
                    s.Append(c);
            return s.ToString();
        }

        // Control characters and line breaks become spaces, runs of spaces one, the ends trimmed, then cut.
        private static string OneLine(string text, int max)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;
            var s = new StringBuilder(text.Length);
            foreach (char c in text)
            {
                char d = c < ' ' || c == '\u007f' ? ' ' : c;
                if (d != ' ' || (s.Length > 0 && s[s.Length - 1] != ' '))
                    s.Append(d);
            }
            string line = s.ToString().Trim();
            if (line.Length <= max)
                return line;
            int cut = char.IsHighSurrogate(line[max - 1]) ? max - 1 : max; // never half an emoji
            return line.Substring(0, cut).TrimEnd();
        }
    }
}
