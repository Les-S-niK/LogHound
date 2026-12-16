using System.Globalization;
using System.Text;
using System.Text.Json;
using LogHound.Core;
using LogHound.Core.Detectors;

if (args.Length == 0)
{
    PrintUsage();
    return 1;
}

string filePath = args[0];
HashSet<int> codes = new() { 401 };
int threshold = 5;
int windowSeconds = 60;
string? reportPath = null;
string mode = "failed";
string format = "text";

for (int i = 1; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--report":
            if (i + 1 >= args.Length)
            {
                Console.WriteLine("Ошибка: не указано значение для --report.");
                return 1;
            }
            reportPath = args[++i];
            if (string.IsNullOrWhiteSpace(reportPath))
            {
                Console.WriteLine("Ошибка: путь для --report не может быть пустым.");
                return 1;
            }
            break;

        case "--codes":
            if (i + 1 >= args.Length)
            {
                Console.WriteLine("Ошибка: не указано значение для --codes.");
                return 1;
            }
            codes.Clear();
            string[] rawCodes = args[++i].Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (rawCodes.Length == 0)
            {
                Console.WriteLine("Ошибка: список кодов не может быть пустым.");
                return 1;
            }
            foreach (string raw in rawCodes)
            {
                if (!int.TryParse(raw.Trim(), out int code))
                {
                    Console.WriteLine($"Ошибка: код '{raw}' не является числом.");
                    return 1;
                }
                codes.Add(code);
            }
            break;

        case "--threshold":
            if (i + 1 >= args.Length || !int.TryParse(args[++i], out threshold))
            {
                Console.WriteLine("Ошибка: параметр --threshold должен быть числом.");
                return 1;
            }
            if (threshold < 1)
            {
                Console.WriteLine("Ошибка: параметр --threshold должен быть не менее 1.");
                return 1;
            }
            break;

        case "--window":
            if (i + 1 >= args.Length || !int.TryParse(args[++i], out windowSeconds))
            {
                Console.WriteLine("Ошибка: параметр --window должен быть числом.");
                return 1;
            }
            if (windowSeconds < 1)
            {
                Console.WriteLine("Ошибка: параметр --window должен быть не менее 1.");
                return 1;
            }
            break;

        case "--mode":
            if (i + 1 >= args.Length)
            {
                Console.WriteLine("Ошибка: не указано значение для --mode.");
                return 1;
            }
            mode = args[++i].Trim().ToLowerInvariant();
            if (mode != "failed" && mode != "scan")
            {
                Console.WriteLine("Ошибка: параметр --mode должен быть failed или scan.");
                return 1;
            }
            break;

        case "--format":
            if (i + 1 >= args.Length)
            {
                Console.WriteLine("Ошибка: не указано значение для --format.");
                return 1;
            }
            format = args[++i].Trim().ToLowerInvariant();
            if (format != "text" && format != "json")
            {
                Console.WriteLine($"Ошибка: неизвестный формат '{format}'. Допустимые значения: text, json.");
                return 1;
            }
            break;

        default:
            Console.WriteLine($"Ошибка: неизвестный параметр '{args[i]}'.");
            PrintUsage();
            return 1;
    }
}

if (!File.Exists(filePath))
{
    PrintFileNotFound(filePath);
    return 1;
}

bool isJson = format == "json";

if (!TryParseFile(filePath, printStats: !isJson, out List<LogEntry> entries))
{
    return 1;
}

var settings = new DetectorSettings(codes, threshold, TimeSpan.FromSeconds(windowSeconds));
IDetector detector = CreateDetector(mode, settings);

IReadOnlyList<Finding> findings;
try
{
    findings = detector.Detect(entries);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Ошибка: {ex.Message}");
    return 1;
}

if (isJson)
{
    var jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };
    Console.WriteLine(JsonSerializer.Serialize(findings, jsonOptions));
}
else
{
    Console.WriteLine();
    Console.WriteLine($"Подозрительная активность (найдено: {findings.Count}):");

    if (findings.Count == 0)
    {
        Console.WriteLine("Подозрительной активности не найдено");
    }
    else
    {
        foreach (var finding in findings)
        {
            Console.WriteLine(finding);
        }
    }
}

if (reportPath is not null)
{
    try
    {
        using var writer = new StreamWriter(
            reportPath,
            append: false,
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: true)
        );
        writer.WriteLine("ip,count,first,last");
        foreach (var f in findings)
        {
            writer.WriteLine(
                string.Join(
                    ',',
                    Csv(f.Ip),
                    f.Count.ToString(CultureInfo.InvariantCulture),
                    Csv(f.First.ToString("O", CultureInfo.InvariantCulture)),
                    Csv(f.Last.ToString("O", CultureInfo.InvariantCulture))
                )
            );
        }
    }
    catch (Exception ex)
        when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
    {
        Console.WriteLine($"Ошибка: не удалось записать отчёт в `{reportPath}`: {ex.Message}");
        return 1;
    }
}

return 0;

static IDetector CreateDetector(string mode, DetectorSettings settings) =>
    mode switch
    {
        "scan" => new ScanDetector(settings),
        _ => new FailedRequestDetector(settings),
    };

static void PrintUsage()
{
    Console.WriteLine("Ошибка: неверные аргументы.");
    Console.WriteLine(
        "Использование: LogHound.Cli <путь_к_файлу> [--mode failed|scan] [--codes 401,403] [--threshold 5] [--window 60] [--format text|json] [--report <путь_к_файлу.csv>]"
    );
}

static void PrintFileNotFound(string filePath)
{
    Console.WriteLine($"Ошибка: файл не найден: {filePath}");
}

static bool TryParseFile(string filePath, bool printStats, out List<LogEntry> entries)
{
    entries = new List<LogEntry>();
    int totalLines = 0;
    int parsedLines = 0;
    int unparsedLines = 0;

    try
    {
        foreach (string line in File.ReadLines(filePath))
        {
            totalLines++;

            LogEntry? entry = LogParser.Parse(line);

            if (entry is not null)
            {
                parsedLines++;
                entries.Add(entry);
            }
            else
            {
                unparsedLines++;
            }
        }
    }
    catch (IOException)
    {
        Console.WriteLine("Ошибка: не удалось прочитать файл.");
        return false;
    }
    catch (UnauthorizedAccessException)
    {
        Console.WriteLine("Ошибка: нет доступа к файлу.");
        return false;
    }
    catch
    {
        Console.WriteLine("Ошибка при чтении парсинге.");
        return false;
    }

    if (printStats)
    {
        Console.WriteLine($"Всего строк: {totalLines}");
        Console.WriteLine($"Распознано: {parsedLines}");
        Console.WriteLine($"Не распознано: {unparsedLines}");
    }

    return true;
}

static string Csv(string value) =>
    value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
        ? "\"" + value.Replace("\"", "\"\"") + "\""
        : value;
