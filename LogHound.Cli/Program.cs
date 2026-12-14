using System;
using System.Globalization;
using System.IO;
using System.Text;
using LogHound.Core;
using LogHound.Core.Detector;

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

for (int i = 1; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--report":
            if (i + 1 >= args.Length)
            {
                Console.WriteLine("Ошибка: не указано значение для --report");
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
                Console.WriteLine("Ошибка: параметр --threshold должен быть не меньше 1.");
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
                Console.WriteLine("Ошибка: параметр --window должен быть не меньше 1.");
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

if (!TryParseFile(filePath, out List<LogEntry> entries))
{
    return 1;
}

var settings = new DetectorSettings(codes, threshold, TimeSpan.FromSeconds(windowSeconds));
var detector = new FailedRequestDetector(settings);
var findings = detector.Detect(entries);

Console.WriteLine();
Console.WriteLine($"Подозрительный трафик (найдено: {findings.Count}):");

if (findings.Count == 0)
{
    Console.WriteLine("Подозрительных запросов не обнаружено.");
}
else
{
    foreach (var finding in findings)
    {
        Console.WriteLine(finding);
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
        when (ex
                is IOException
                    or UnauthorizedAccessException
                    or DirectoryNotFoundException
                    or PathTooLongException
                    or NotSupportedException
        )
    {
        Console.WriteLine($"Ошибка: не удалось записать отчёт в `{reportPath}`: {ex.Message}");
        return 1;
    }
}

return 0;

static void PrintUsage()
{
    Console.WriteLine("Ошибка: неверные аргументы.");
    Console.WriteLine(
        "Использование: LogHound.Cli <путь_к_файлу> [--codes 401,403] [--threshold 5] [--window 60]"
    );
}

static void PrintFileNotFound(string filePath)
{
    Console.WriteLine($"Ошибка: файл не найден: {filePath}");
}

static bool TryParseFile(string filePath, out List<LogEntry> entries)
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
        Console.WriteLine("Ошибка в процессе парсинга.");
        return false;
    }

    Console.WriteLine($"Всего строк: {totalLines}");
    Console.WriteLine($"Разобрано: {parsedLines}");
    Console.WriteLine($"Не разобрано: {unparsedLines}");

    return true;
}

static string Csv(string value) =>
    value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
        ? "\"" + value.Replace("\"", "\"\"") + "\""
        : value;
