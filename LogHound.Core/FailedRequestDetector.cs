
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

public class FailedRequestDetector
{
    private DetectorSettings settings;

    public FailedRequestDetector(DetectorSettings settings)
    {
        this.settings = settings;
    }
    public IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries)
    {
        throw new NotImplementedException();
    }
}
