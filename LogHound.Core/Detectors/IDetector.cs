namespace LogHound.Core.Detectors;

public interface IDetector
{
    IReadOnlyList<Finding> Detect(IEnumerable<LogEntry> entries);
}