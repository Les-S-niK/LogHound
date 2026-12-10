namespace LogHound.Core.Detector;

public class DetectorSettings
{
    public ISet<int> Codes { get; set; }
    public int Threshold { get; set; }
    public TimeSpan Window { get; set; }

    public DetectorSettings(ISet<int> codes, int threshold, TimeSpan window)
    {
        Codes = codes;
        Threshold = threshold;
        Window = window;
    }
}

public class FailedRequestDetector
{
    private DetectorSettings settings;

    public FailedRequestDetector(DetectorSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (settings.Codes.Count == 0 || settings.Codes is null)
        {
            throw new ArgumentNullException(nameof(settings), "Codes must be a non-empty set.");
        }
        if (settings.Threshold < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(settings),
                                                  "Threshold must be at least 1.");
        }
        this.settings = settings;
    }
    public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);

        var findings = new List<Finding>();
        var groupedByIp = entries.Where(e => settings.Codes.Contains(e.Status)).GroupBy(e => e.Ip);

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
        if (group.Count() < settings.Threshold)
        {
            return null;
        }

        var sortedEntries = group.OrderBy(e => e.Time).ToList();
        return FindBestWindow(group, sortedEntries);
    }

    private Finding? FindBestWindow(IGrouping<string, LogEntry> group,
                                    List<LogEntry> sortedEntries)
    {
        int left = 0;
        Finding? bestWindow = null;

        for (int right = 0; right < sortedEntries.Count; right++)
        {
            while (sortedEntries[right].Time - sortedEntries[left].Time > settings.Window)
            {
                left++;
            }
            int currentCount = right - left + 1;
            if (currentCount >= settings.Threshold)
            {
                if (bestWindow is null || currentCount > bestWindow.Count)
                {
                    bestWindow = new Finding(group.Key, currentCount, sortedEntries[left].Time,
                                             sortedEntries[right].Time);
                }
            }
        }

        return bestWindow;
    }
}
