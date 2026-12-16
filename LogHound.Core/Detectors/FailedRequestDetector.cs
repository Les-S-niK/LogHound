namespace LogHound.Core.Detectors;

public class FailedRequestDetector : IDetector
{
    private readonly DetectorSettings _settings;

    public FailedRequestDetector(DetectorSettings settings)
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
            .Where(e => _settings.Codes.Contains(e.Status))
            .GroupBy(e => e.Ip);

        foreach (var group in groupedByIp)
        {
            Finding? found = DetectFinding(group);
            if (found is not null)
            {
                findings.Add(found);
            }
        }

        return findings;
    }

    private Finding? DetectFinding(IGrouping<string, LogEntry> group)
    {
        if (group.Count() < _settings.Threshold)
        {
            return null;
        }

        var sortedEntries = group.OrderBy(e => e.Time).ToList();
        return FindBestWindow(group, sortedEntries);
    }

    private Finding? FindBestWindow(IGrouping<string, LogEntry> group, List<LogEntry> sortedEntries)
    {
        int left = 0;
        Finding? bestWindow = null;

        for (int right = 0; right < sortedEntries.Count; right++)
        {
            while (sortedEntries[right].Time - sortedEntries[left].Time > _settings.Window)
            {
                left++;
            }

            int currentCount = right - left + 1;
            if (currentCount >= _settings.Threshold)
            {
                if (bestWindow is null || currentCount > bestWindow.Count)
                {
                    bestWindow = new Finding(
                        group.Key,
                        currentCount,
                        sortedEntries[left].Time,
                        sortedEntries[right].Time);
                }
            }
        }

        return bestWindow;
    }
}