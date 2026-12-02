namespace LogHound.Tests;
using LogHound.Core;
using Newtonsoft.Json.Linq;

public class LogParserTests
{
    private static DateTimeOffset Msk(int y, int mo, int d, int h, int mi, int s) =>
    new DateTimeOffset(y, mo, d, h, mi, s, TimeSpan.FromHours(3));

    public static TheoryData<string, LogEntry> ValidLines => new()
    {
        {
            "192.168.1.5 - - [01/Dec/2026:10:15:32 +0300] \"GET /index.html HTTP/1.1\" 200 1024",
            new LogEntry("192.168.1.5", Msk(2026, 12, 1, 10, 15, 32), "GET",  "/index.html", 200)
        },
        {
            "192.168.1.5 - - [01/Dec/2026:10:15:40 +0300] \"GET /about HTTP/1.1\" 200 512",
            new LogEntry("192.168.1.5", Msk(2026, 12, 1, 10, 15, 40), "GET",  "/about",      200)
        },
        {
            "10.0.0.7 - - [01/Dec/2026:10:16:01 +0300] \"POST /login HTTP/1.1\" 401 512",
            new LogEntry("10.0.0.7",   Msk(2026, 12, 1, 10, 16, 1),  "POST", "/login",      401)
        },
        {
            "10.0.0.7 - - [01/Dec/2026:10:16:03 +0300] \"POST /login HTTP/1.1\" 401 512",
            new LogEntry("10.0.0.7",   Msk(2026, 12, 1, 10, 16, 3),  "POST", "/login",      401)
        },
        {
            "10.0.0.7 - - [01/Dec/2026:10:16:05 +0300] \"POST /login HTTP/1.1\" 401 512",
            new LogEntry("10.0.0.7",   Msk(2026, 12, 1, 10, 16, 5),  "POST", "/login",      401)
        },
        {
            "10.0.0.7 - - [01/Dec/2026:10:16:07 +0300] \"POST /login HTTP/1.1\" 401 512",
            new LogEntry("10.0.0.7",   Msk(2026, 12, 1, 10, 16, 7),  "POST", "/login",      401)
        },
        {
            "10.0.0.7 - - [01/Dec/2026:10:16:09 +0300] \"POST /login HTTP/1.1\" 401 512",
            new LogEntry("10.0.0.7",   Msk(2026, 12, 1, 10, 16, 9),  "POST", "/login",      401)
        },
        {
            "172.16.0.3 - - [01/Dec/2026:10:17:11 +0300] \"GET /admin HTTP/1.1\" 404 256",
            new LogEntry("172.16.0.3", Msk(2026, 12, 1, 10, 17, 11), "GET",  "/admin",      404)
        },
        {
            "192.168.1.9 - - [01/Dec/2026:10:18:45 +0300] \"POST /login HTTP/1.1\" 200 512",
            new LogEntry("192.168.1.9", Msk(2026, 12, 1, 10, 18, 45), "POST", "/login",     200)
        },
    };

    [Theory]
    [MemberData(nameof(ValidLines))]
    public void TestParseValidString(string line, LogEntry expected)
    {
        var actual = LogParser.Parse(line);

        Assert.NotNull(actual);
        Assert.Equal(expected.Ip,actual!.Ip);
        Assert.Equal(expected.Time,actual.Time);
        Assert.Equal(expected.Method,actual.Method);
        Assert.Equal(expected.Path,actual.Path);
        Assert.Equal(expected.Status,actual.Status);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("aboba-bpbaba")]
    [InlineData("Ne chitai eto")]
    [InlineData("192.168.1.5 - - [01/Dec/2026:10:15:32 +0300]")]
    [InlineData("192.168.1.5 - - ")]
    public void TestParseInvalidArgument (string? arg)
    {
        Assert.Null(LogParser.Parse(arg));
    }
}