
using LogHound.Core;

namespace Detector;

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

public static class FailedRequestDetector
{
    public static IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries,
                                                DetectorSettings settings)
    {
        throw new NotImplementedException();
    }
}
