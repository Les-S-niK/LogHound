using LogHound.Core;
using LogHound.Core.Detector;
namespace LogHound.Tests;

public class DetectorTests
{
    private static readonly DateTimeOffset T0 =
        new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);

    
    private static LogEntry Entry(string ip, int statusCode, double seconds) =>
        new(ip, T0.AddSeconds(seconds), "GET", "/api/test", statusCode);

    
    private static DetectorSettings Settings(int[] codes, int threshold, int windowSeconds) =>
        new(new HashSet<int>(codes), threshold, TimeSpan.FromSeconds(windowSeconds));
    [Fact]
    public void Ctor_EmptyCodes_ThrowsArgumentNullException()
    {
        var settings = Settings(Array.Empty<int>(), 3, 60);
        Assert.Throws<ArgumentNullException>(()=> new FailedRequestDetector(settings));
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ThresholdLessThan1(int threshold)
    {
        var settings = Settings(new[]{401},threshold,60);
        Assert.Throws<ArgumentOutOfRangeException>(()=> new FailedRequestDetector(settings));
    }
    [Fact]
     public void Detect_ExactlyThresholdInWindow_ReturnsFinding()
    {
        var detector = new FailedRequestDetector(Settings(new[] { 401 }, 3, 60));

        var entries = new[]
        {
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 401, 20),
            Entry("1.1.1.1", 401, 40),
        };

        var findings = detector.Detect(entries);

        Assert.Single(findings);
        Assert.Equal("1.1.1.1", findings[0].Ip);
    }

    [Fact]
    public void Detect_OneLessThanThreshold_ReturnsNoFinding()
    {
        var detector = new FailedRequestDetector(Settings(new[]{401},3,60));

        var entries = new[]
        {
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 401, 20),
        };
        
        var findings = detector.Detect(entries);
        Assert.Empty(findings);
    }

    [Fact]
    public void Detect_ConsecutiveButWiderThanWindow_ReturnsNoFinding()
    {
        var detector = new FailedRequestDetector(Settings(new[]{401},3,20));

        var entries = new[]
        {
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 401, 30),
            Entry("1.1.1.1",401,60),
        };
        
        var findings = detector.Detect(entries);

        Assert.Empty(findings);
    }

    [Fact]
    public void Two_IP_Addresses_The_Attack_Is_Coming_From_Only_One_Of_Them()
    {
        var detector = new FailedRequestDetector(Settings(new[]{401},3,60));

        var entries = new[]
        {
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 401, 15),
            Entry("1.1.1.1",401,20),
            Entry("2.2.2.2",401,30),
            Entry("2.2.2.2",401,50),
        };

        var findings = detector.Detect(entries);

        Assert.Single(findings);
        Assert.Equal("1.1.1.1",findings[0].Ip);
    }

    [Fact]
    public void Entries_NOT_In_Order()
    {
        var detector = new FailedRequestDetector(Settings(new[]{401},3,60));
        
        var entries = new[]
        {
            Entry("1.1.1.1",401,20),
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 401, 15),
            Entry("2.2.2.2",200,30), 
            Entry("2.2.2.2",200,50),
        };

        var findings = detector.Detect(entries);

        Assert.Single(findings);
    }

    [Fact]
    public void Detect_MultipleCodes_CombinedCountProducesFinding()
    {
        var detector = new FailedRequestDetector(Settings(new[]{401,403},3,60));
        
        var entries = new[]
        {
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 403, 15),
            Entry("1.1.1.1",401,20),
        };

        var findings = detector.Detect(entries);

        Assert.Single(findings);
    }

    [Fact]
    public void Detect_SingleCode_IgnoresOtherCodes()
    {
        var detector = new FailedRequestDetector(Settings(new[]{401},3,60));

        var entries = new[]
        {
            Entry("1.1.1.1", 401, 0),
            Entry("1.1.1.1", 403, 15),
            Entry("1.1.1.1",401,20),
        };

        var findings = detector.Detect(entries);

        Assert.Empty(findings);
    }


    
}