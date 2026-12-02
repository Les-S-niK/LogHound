using System.Globalization;
using System.Text.RegularExpressions;

namespace LogHound.Core;

public static class LogParser
{
    private static readonly Regex LogRegex =
        new(@"^(\S+) - - \[([^\]]+)\] ""(\S+) (\S+) (\S+)"" (\d+) \d+$", RegexOptions.Compiled);

    public static LogEntry? Parse(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        try
        {
            return MatchLogRegex(line);
        }
        catch
        {
            return null;
        }
    }

    private static LogEntry? MatchLogRegex(string line)
    {
        Match match = LogRegex.Match(line);
        if (!match.Success)
            return null;

        return LogRegexMatchToLogEntry(match);
    }

    private static LogEntry LogRegexMatchToLogEntry(Match match)
    {
        const string dateFormat = "dd/MMM/yyyy:HH:mm:ss zzz";

        var ip = match.Groups[1].Value;
        var time = DateTimeOffset.ParseExact(match.Groups[2].Value, dateFormat,
                                             CultureInfo.InvariantCulture);
        var method = match.Groups[3].Value;
        var path = match.Groups[4].Value;
        var status = int.Parse(match.Groups[6].Value);

        return new LogEntry(ip, time, method, path, status);
    }
}
