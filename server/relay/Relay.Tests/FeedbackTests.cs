using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

public sealed class FeedbackTests : IDisposable
{
    const string Token = "0123456789abcdef-test";
    // As the game's JsonUtility writes one (its FeedbackTests holds the same text).
    const string Crane = """{"v":"1.0.3","p":"android","device":"samsung SM-A515F","where":"results","level":"town-01","mood":1,"text":"The crane is great"}""";

    readonly string folder = Directory.CreateTempSubdirectory("relay-feedback").FullName;

    public void Dispose() => Directory.Delete(folder, true);

    WebApplicationFactory<Program> Start(params (string Key, string Value)[] settings) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("Relay:FeedbackDatabase", Path.Combine(folder, "feedback.db"));
            b.UseSetting("Relay:AdminToken", Token);
            foreach (var (key, value) in settings) b.UseSetting("Relay:" + key, value);
        });

    static Task<HttpResponseMessage> Post(HttpClient http, string body) =>
        http.PostAsync("/feedback", new StringContent(body, Encoding.UTF8, "application/json"));

    static string Message(string text = "too hard", int mood = 0, string where = "settings", string level = "") =>
        JsonSerializer.Serialize(new { v = "1.0.3", p = "web", device = "", where, level, mood, text });

    static async Task<FeedbackRow[]> Rows(HttpClient http, string query = "")
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/admin/feedback" + query);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        var response = await http.SendAsync(request);
        Assert.Equal(200, (int)response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<FeedbackRow[]>())!;
    }

    [Fact]
    public async Task EachMessage_IsARow_TheNewestFirst()
    {
        using var app = Start();
        var http = app.CreateClient();
        Assert.Equal(204, (int)(await Post(http, Crane)).StatusCode);
        Assert.Equal(204, (int)(await Post(http, Message("too hard", where: "levels"))).StatusCode);
        Assert.Equal(204, (int)(await Post(http, Message("", mood: 3))).StatusCode); // a mood alone
        Assert.Equal(204, (int)(await Post(http, Message("Ça marche 💥"))).StatusCode);

        var rows = await Rows(http);
        Assert.Equal(new[] { "Ça marche 💥", "", "too hard", "The crane is great" }, rows.Select(r => r.Text).ToArray());
        var crane = rows[^1];
        Assert.Equal(("1.0.3", "android", "samsung SM-A515F", "results", "town-01", 1),
            (crane.Version, crane.Platform, crane.Device, crane.Where, crane.Level, crane.Mood));
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM-dd"), crane.Day);
        Assert.True(rows[0].Id > crane.Id);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"settings","level":"","mood":1,"text":"","id":"MarkerId"}""")] // a field we don't take
    [InlineData("""{"v":"1.0 3","p":"web","device":"","where":"settings","level":"","mood":1,"text":""}""")] // not a version
    [InlineData("""{"v":"1.0.3","p":"ios","device":"","where":"settings","level":"","mood":1,"text":""}""")] // not a platform we have
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"shop","level":"","mood":1,"text":""}""")] // not one of the buttons
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"settings","level":"a b","mood":1,"text":""}""")] // not a level id
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"settings","level":"","mood":4,"text":""}""")] // no such mood
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"settings","level":"","mood":0,"text":"  "}""")] // nothing said
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"settings","level":"","mood":0,"text":"a\nb"}""")] // two lines
    [InlineData("""{"v":"1.0.3","p":"web","device":"","where":"settings","level":"","mood":0}""")] // no text
    public async Task Junk_IsRefusedAndNothingIsStored(string body)
    {
        using var app = Start();
        var http = app.CreateClient();
        Assert.Equal(400, (int)(await Post(http, body)).StatusCode);
        Assert.Empty(await Rows(http));
    }

    [Fact]
    public async Task OverTheCaps_IsRefused()
    {
        using var app = Start();
        var http = app.CreateClient();
        Assert.Equal(400, (int)(await Post(http, Message(new string('x', Feedback.MaxText + 1)))).StatusCode);
        Assert.Equal(413, (int)(await Post(http, Message(new string('x', 5000)))).StatusCode); // over the body cap
        Assert.Equal(204, (int)(await Post(http, Message(new string('"', Feedback.MaxText)))).StatusCode); // escaped, still in
    }

    [Fact]
    public async Task OneAddress_IsRateLimited()
    {
        using var app = Start(("FeedbackPerHour", "2"));
        var http = app.CreateClient();
        Assert.Equal(204, (int)(await Post(http, Crane)).StatusCode);
        Assert.Equal(204, (int)(await Post(http, Crane)).StatusCode);
        Assert.Equal(429, (int)(await Post(http, Crane)).StatusCode);
        Assert.Equal(2, (await Rows(http)).Length);
    }

    [Fact]
    public async Task TheFile_HoldsOnlySoMany()
    {
        using var app = Start(("FeedbackRows", "2"));
        var http = app.CreateClient();
        foreach (var text in new[] { "a", "b", "c" })
            Assert.Equal(204, (int)(await Post(http, Message(text))).StatusCode);
        Assert.Equal(new[] { "b", "a" }, (await Rows(http)).Select(r => r.Text).ToArray());
    }

    [Fact]
    public async Task NothingButTheMessageIsStored()
    {
        using (var app = Start())
        {
            var bytes = Encoding.UTF8.GetBytes(Crane);
            var ctx = await app.Server.SendAsync(c =>
            {
                c.Connection.RemoteIpAddress = IPAddress.Parse("203.0.113.77");
                c.Request.Method = "POST";
                c.Request.Path = "/feedback";
                c.Request.ContentType = "application/json";
                c.Request.Headers.UserAgent = "MarkerAgent/9 (MarkerPhone 12)";
                c.Request.Body = new MemoryStream(bytes);
            });
            Assert.Equal(204, ctx.Response.StatusCode);
        }

        foreach (var file in Directory.GetFiles(folder))
        {
            string text;
            try { text = Encoding.Latin1.GetString(File.ReadAllBytes(file)); }
            catch (FileNotFoundException) { continue; } // the -wal, checkpointed into the file as the app closed
            Assert.DoesNotContain("203.0.113", text);
            Assert.DoesNotContain("Marker", text);
        }
        using var db = new SqliteConnection("Data Source=" + Path.Combine(folder, "feedback.db"));
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = "SELECT name FROM pragma_table_info('feedback')";
        using var r = cmd.ExecuteReader();
        var columns = new List<string>();
        while (r.Read()) columns.Add(r.GetString(0));
        Assert.Equal(new[] { "id", "day", "version", "platform", "device", "screen", "level", "mood", "text" }, columns);
    }

    [Fact]
    public async Task AdminFeedback_NeedsTheToken()
    {
        using var app = Start();
        var http = app.CreateClient();
        Assert.Equal(404, (int)(await http.GetAsync("/admin/feedback")).StatusCode);
        Assert.Empty(await Rows(http, "?from=2026-01-01"));
        var bad = new HttpRequestMessage(HttpMethod.Get, "/admin/feedback?from=yesterday");
        bad.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token);
        Assert.Equal(400, (int)(await http.SendAsync(bad)).StatusCode);
    }

    [Fact]
    public async Task WithoutADatabase_NoFeedback_AndTheRelayRuns()
    {
        using var app = Start(("FeedbackDatabase", ""));
        var http = app.CreateClient();
        Assert.Equal(404, (int)(await Post(http, Crane)).StatusCode);
        Assert.Equal("ok", await http.GetStringAsync("/health"));
    }

    [Fact]
    public async Task BrowserBuild_MayPostFromAnotherSite()
    {
        using var app = Start();
        var http = app.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Options, "/feedback");
        request.Headers.Add("Origin", "https://html-classic.itch.zone");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "content-type");
        var response = await http.SendAsync(request);
        Assert.Equal("*", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
    }
}
