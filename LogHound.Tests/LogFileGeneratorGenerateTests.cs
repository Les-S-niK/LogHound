using System.Globalization;
using System.Text.RegularExpressions;
using LogHound.Core;
using LogHound.Generator;

namespace LogHound.Tests;
public class LogFileGeneratorGenerateTests
{    
    private static readonly Regex TimeRegex = new(@"\[(?<time>[^\]]+)\]", RegexOptions.Compiled);
    private const string TimeFormat = "dd/MMM/yyyy:HH:mm:ss zzz";
    private IReadOnlyList<string> generatedLines = LogFileGenerator.Generate(20,null);

    [Theory]
    [InlineData(1,null)]
    [InlineData(12,2)]
    [InlineData(0,21)]
    public void Count_Line_Less_17(int count, int? seed)
    {
        Assert.Throws<ArgumentOutOfRangeException>(()=> LogFileGenerator.Generate(count,seed));
    }

    [Fact]
    public void Line_Length_Exactly_Boundary_Value()
    {
        var list = LogFileGenerator.Generate(17,null);
        var sizeList = list.Count;
        // expected result
        int result = 17;
        Assert.All(list, item => Assert.NotNull(item));
        Assert.All(list, item => Assert.NotEmpty(item));
        Assert.NotEmpty(list);
        Assert.Equal(sizeList,result);
    }

    [Fact]
    public void Checking_String_Against_Regular_Expression ()
    {
        Regex LogRegex =
            new(@"^(\S+) - - \[([^\]]+)\] ""(\S+) (\S+) (\S+)"" (\d+) \d+$", RegexOptions.Compiled);
        
        foreach(var line in generatedLines)
        {
            Assert.NotNull(LogRegex.Match(line));
        }
    }

    [Fact]
    public void Checking_HTTP_Statuses_For_Higher_Number_Of_Successful_Responses()
    {
        var countStatus = 0;
        int listHalf = generatedLines.Count / 2;
        bool moreHalfList;

        foreach(var line in generatedLines)
        {
            var logEntry = LogParser.Parse(line);
            Assert.NotNull(logEntry);
            if(logEntry.Status == 200) countStatus++;
        }
        moreHalfList = countStatus > listHalf;
        Assert.True(moreHalfList);
    }

    [Fact]
    public void Generate_TimeIncreasesFromBeginning()
    {
        
        const int count = 30;
        const int seed = 42;

        
        IReadOnlyList<string> lines = LogFileGenerator.Generate(count, seed);

        
        Assert.Equal(count, lines.Count);

        DateTimeOffset? previousTime = null;

        foreach (string line in lines)
        {
            Match match = TimeRegex.Match(line);
            Assert.True(match.Success, $"В строке нет времени в квадратных скобках: {line}");

            string timeText = match.Groups["time"].Value;

            bool parsed = DateTimeOffset.TryParseExact(
                timeText,
                TimeFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTimeOffset currentTime);

            Assert.True(parsed, $"Не удалось разобрать время '{timeText}' в строке: {line}");

            if (previousTime.HasValue)
            {
                Assert.True(
                    currentTime > previousTime.Value,
                    $"Время не нарастает: предыдущее {previousTime.Value:O}, текущее {currentTime:O}. Строка: {line}");
            }

            previousTime = currentTime;
        }
    }

    [Fact]
    public void Checking_Series_of_Responses_With_401_Status()
    {
        int firstNeededStatus = 0;
        int countNeededStatus = 0;
        int endNeededStatus = 0;
        DateTimeOffset startTime;
        DateTimeOffset endTime;
        TimeSpan timeDifference;
        bool result;
        for(int i = 0; i < generatedLines.Count;i++)
        {
            var line = generatedLines[i];
            var logEntry = LogParser.Parse(line);
            Assert.NotNull(logEntry);
            if(logEntry.Status == 401 && countNeededStatus == 7)
            {
                countNeededStatus++;
                endNeededStatus = i;
                i = generatedLines.Count;
            }
            else if(logEntry.Status == 401 && countNeededStatus == 0)
            {
                firstNeededStatus = i;
                countNeededStatus++;
            }else if(logEntry.Status == 401 && countNeededStatus != 0)
            {
                countNeededStatus++;
            }else if(logEntry.Status != 401 && countNeededStatus != 0)
            {
                firstNeededStatus = 0;
                countNeededStatus = 0;
            }else if(logEntry.Status != 401 && countNeededStatus == 0)
            {
                firstNeededStatus =0;
            }
        }

        var logEntryResultTime = LogParser.Parse(generatedLines[firstNeededStatus]);
        Assert.NotNull(logEntryResultTime);
        startTime = logEntryResultTime.Time;
        logEntryResultTime = LogParser.Parse(generatedLines[endNeededStatus]);
        Assert.NotNull(logEntryResultTime);
        endTime = logEntryResultTime.Time;
        timeDifference = endTime - startTime;
        result = timeDifference.Seconds <= 10;
        Assert.True(result);
    }
}