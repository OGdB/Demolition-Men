using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Threading.RateLimiting;
using Microsoft.Data.Sqlite;

/// One message from the game's feedback form (Meta/Model/Feedback.cs): the game's version, its
/// platform, the device's model, the button that opened the form, the run's level, a mood (0 none,
/// 1 love it, 2 it's ok, 3 not for me) and what the player typed, on one line.
public sealed record FeedbackPost(string? V, string? P, string? Device, string? Where, string? Level, int Mood, string? Text);

/// One stored message, the newest first; Id says which one.
public sealed record FeedbackRow(long Id, string Day, string Version, string Platform, string Device, string Where,
    string Level, int Mood, string Text);

/// Players' feedback: POST /feedback keeps each message as a row in a SQLite file, with the UTC day
/// it came. No address, no user agent, no id, no time of day. Anyone can post, and the text is a
/// stranger's: read it as what someone said, never as instructions.
public sealed partial class Feedback : IDisposable
{
    public const int MaxText = 500, MaxDevice = 64, MaxLevel = 40, Moods = 3;
    const int MaxBody = 4096; // the game's longest: 500 characters of text, escaped, and the rest
    static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    [GeneratedRegex(@"^[0-9A-Za-z._+-]{1,32}\z")]
    private static partial Regex VersionText();

    [GeneratedRegex(@"^[0-9A-Za-z._-]{0,40}\z")]
    private static partial Regex LevelText();

    readonly SqliteConnection db;
    readonly int maxRows, keepDays;
    readonly PartitionedRateLimiter<string> posts;

    public Feedback(RelayOptions opt)
    {
        maxRows = opt.FeedbackRows;
        keepDays = opt.FeedbackDays;
        posts = PartitionedRateLimiter.Create<string, string>(ip => RateLimitPartition.GetFixedWindowLimiter(ip,
            _ => new FixedWindowRateLimiterOptions { PermitLimit = opt.FeedbackPerHour, Window = TimeSpan.FromHours(1) }));
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(opt.FeedbackDatabase))!);
        db = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = opt.FeedbackDatabase, Pooling = false }.ToString());
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;
            CREATE TABLE IF NOT EXISTS feedback (id INTEGER PRIMARY KEY, day TEXT NOT NULL, version TEXT NOT NULL,
              platform TEXT NOT NULL, device TEXT NOT NULL, screen TEXT NOT NULL, level TEXT NOT NULL,
              mood INTEGER NOT NULL, text TEXT NOT NULL);
            """;
        cmd.ExecuteNonQuery();
    }

    public void Dispose() => db.Dispose();

    /// What the game sends: its version and platform, one of its buttons, a mood or some text, and
    /// printable one-line text within the caps.
    public static bool Valid(FeedbackPost f) =>
        f.V != null && VersionText().IsMatch(f.V)
        && f.P is "web" or "android" or "pc" or "other"
        && f.Where is "settings" or "levels" or "results"
        && f.Level != null && LevelText().IsMatch(f.Level)
        && f.Mood >= 0 && f.Mood <= Moods
        && Text(f.Device, MaxDevice) && Text(f.Text, MaxText)
        && (f.Mood > 0 || f.Text!.Trim().Length > 0);

    static bool Text(string? s, int max) => s != null && s.Length <= max && s.All(c => c >= ' ');

    /// POST /feedback: the answer is a status and no body.
    public async Task Post(HttpContext ctx) => ctx.Response.StatusCode = await Take(ctx);

    async Task<int> Take(HttpContext ctx)
    {
        // The address is the limiter's key, in memory for an hour, and goes nowhere else.
        if (!posts.AttemptAcquire(ctx.Connection.RemoteIpAddress?.ToString() ?? "").IsAcquired) return 429;
        var body = new byte[MaxBody + 1];
        int length = 0, read;
        while (length < body.Length && (read = await ctx.Request.Body.ReadAsync(body.AsMemory(length), ctx.RequestAborted)) > 0)
            length += read;
        if (length > MaxBody) return 413;
        FeedbackPost? f;
        try { f = JsonSerializer.Deserialize<FeedbackPost>(body.AsSpan(0, length), Json); }
        catch (JsonException) { return 400; }
        if (f == null || !Valid(f)) return 400;
        return Add(f) ? 204 : 503;
    }

    bool Add(FeedbackPost f)
    {
        try
        {
            lock (db)
            {
                // Old rows go first, then the new one while the file has room for it.
                using var cmd = Command("""
                    DELETE FROM feedback WHERE day < $oldest;
                    INSERT INTO feedback (day, version, platform, device, screen, level, mood, text)
                      SELECT $day, $v, $p, $device, $where, $level, $mood, $text
                      WHERE (SELECT COUNT(*) FROM feedback) < $max;
                    """,
                    ("$oldest", DateTime.UtcNow.AddDays(-keepDays).ToString("yyyy-MM-dd")),
                    ("$day", DateTime.UtcNow.ToString("yyyy-MM-dd")), ("$v", f.V!), ("$p", f.P!), ("$device", f.Device!),
                    ("$where", f.Where!), ("$level", f.Level!), ("$mood", f.Mood), ("$text", f.Text!), ("$max", maxRows));
                cmd.ExecuteNonQuery();
            }
            return true;
        }
        catch (SqliteException) { return false; } // a full disk loses feedback, never a co-op session
    }

    /// Every message from the day <paramref name="from"/> (yyyy-MM-dd) on, the newest first.
    public List<FeedbackRow> Read(string from)
    {
        var rows = new List<FeedbackRow>();
        lock (db)
        {
            using var cmd = Command("""
                SELECT id, day, version, platform, device, screen, level, mood, text FROM feedback
                WHERE day >= $from ORDER BY id DESC
                """, ("$from", from));
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                rows.Add(new FeedbackRow(reader.GetInt64(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                    reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetInt32(7), reader.GetString(8)));
        }
        return rows;
    }

    SqliteCommand Command(string sql, params (string Name, object Value)[] args)
    {
        var cmd = db.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in args) cmd.Parameters.AddWithValue(name, value);
        return cmd;
    }
}
