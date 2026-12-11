using System.Globalization;
using LogHound.Core;

namespace LogHound.Generator;

public static class LogFileGenerator
{
    private static readonly string[] Methods = { "GET", "POST", "PUT", "DELETE" };

    private static readonly string[] Paths =
    {
        "/",
        "/index.html",
        "/about",
        "/login",
        "/logout",
        "/admin",
        "/api/users",
        "/api/products",
        "/api/orders",
        "/profile",
    };

    private static readonly int[] ErrorStatuses = { 301, 400, 403, 404, 500 };

    public static IReadOnlyList<string> Generate(int count, int? seed = null)
    {
        if (count < 17)
        {
            throw new ArgumentOutOfRangeException(nameof(count));
        }
        Random random = seed.HasValue ? new Random(seed.Value) : new Random();

        string[] ips = Enumerable.Range(1, 25).Select(i => $"10.0.0.{i}").ToArray();

        int burstStart = random.Next(0, count - 7);
        string burstIp = ips[random.Next(ips.Length)];

        DateTimeOffset startTime = new(2026, 12, 1, 10, 0, 0, TimeSpan.FromHours(3));

        int required200 = count / 2 + 1;
        int generated200 = 0;

        var entries = new List<string>(count);

        for (int i = 0; i < count; i++)
        {
            bool isBurst = i >= burstStart && i < burstStart + 8;

            LogEntry entry = GenerateEntry(
                i,
                isBurst,
                burstIp,
                ips,
                startTime,
                required200,
                ref generated200,
                random
            );

            entries.Add(FormatEntry(entry, random));
        }

        return entries;
    }

    private static LogEntry GenerateEntry(
        int index,
        bool isBurst,
        string burstIp,
        string[] ips,
        DateTimeOffset startTime,
        int required200,
        ref int generated200,
        Random random
    )
    {
        string ip = isBurst ? burstIp : ips[random.Next(ips.Length)];

        int status;

        if (isBurst)
        {
            status = 401;
        }
        else if (generated200 < required200)
        {
            status = 200;
            generated200++;
        }
        else if (random.Next(100) < 80)
        {
            status = 200;
            generated200++;
        }
        else
        {
            status = ErrorStatuses[random.Next(ErrorStatuses.Length)];
        }

        return new LogEntry(
            ip,
            startTime.AddSeconds(index),
            Methods[random.Next(Methods.Length)],
            Paths[random.Next(Paths.Length)],
            status
        );
    }

    private static string FormatEntry(LogEntry entry, Random random)
    {
        string time = entry.Time.ToString("dd/MMM/yyyy:HH:mm:ss zzz", CultureInfo.InvariantCulture);

        int bytes = random.Next(128, 8193);

        return $"{entry.Ip} - - [{time}] "
            + $"\"{entry.Method} {entry.Path} HTTP/1.1\" "
            + $"{entry.Status} {bytes}";
    }
}
