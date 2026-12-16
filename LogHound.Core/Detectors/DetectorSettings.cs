namespace LogHound.Core.Detectors;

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