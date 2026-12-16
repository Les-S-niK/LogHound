namespace LogHound.Core.Detectors;

public class ScanDetector : IDetector
{
    private readonly DetectorSettings _settings;

    public ScanDetector(DetectorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (settings.Codes is null || settings.Codes.Count == 0)
        {
            throw new ArgumentNullException(nameof(settings), "Codes must be a non-empty set.");
        }

        if (settings.Threshold < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(settings), "Threshold must be at least 1.");
        }

        _settings = settings;
    }

    public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        var findings = new List<Finding>();

        var groupedByIp = entries
            .Where(e => e.Status == 404)
            .GroupBy(e => e.Ip);

        foreach (var group in groupedByIp)
        {
            var uniqueByPath = group
                .GroupBy(e => e.Path)
                .Select(g => g.OrderBy(e => e.Time).First())
                .OrderBy(e => e.Time)
                .ToList();

            if (uniqueByPath.Count < _settings.Threshold)
                continue;

            int left = 0;
            Finding? best = null;

            for (int right = 0; right < uniqueByPath.Count; right++)
            {
                while (uniqueByPath[right].Time - uniqueByPath[left].Time > _settings.Window)
                    left++;

                int count = right - left + 1;
                if (count >= _settings.Threshold && (best is null || count > best.Count))
                {
                    best = new Finding(group.Key, count, uniqueByPath[left].Time, uniqueByPath[right].Time);
                }
            }

            if (best is not null)
                findings.Add(best);
        }

        return findings;
    }
}
