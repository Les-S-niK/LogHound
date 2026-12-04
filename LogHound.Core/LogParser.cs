using System.Globalization;
using System.Text.RegularExpressions;

namespace LogHound.Core;

public static class LogParser
{
    private static readonly Regex LogRegex = new(@"^(\S+) - - \[([^\]]+)\] ""(\S+) (\S+) (\S+)"" (\d+) \d+$", RegexOptions.Compiled);

    public static LogEntry? Parse(string? line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        try
        {
            var match = LogRegex.Match(line);
            if (!match.Success)
            {
                return null;
            }

            var ip = match.Groups[1].Value;
            var time = DateTimeOffset.ParseExact(
                match.Groups[2].Value,
                "dd/MMM/yyyy:HH:mm:ss zzz",
                CultureInfo.InvariantCulture
            );
            var method = match.Groups[3].Value;
            var path = match.Groups[4].Value;
            var status = int.Parse(match.Groups[6].Value);

            return new LogEntry(ip, time, method, path, status);
        }
        catch
        {
            return null;
        }
    }
}
