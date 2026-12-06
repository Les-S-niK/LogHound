using LogHound.Core;

if (args.Length == 0)
{
    PrintUsage();
    return 1;
}

string filePath = args[0];

if (!File.Exists(filePath))
{
    PrintFileNotFound(filePath);
    return 1;
}

bool parseResult = TryParseFile(filePath);
if (!parseResult)
{
    return 1;
}

return 0;

static void PrintUsage()
{
    Console.WriteLine("Ошибка: не указан путь к файлу.");
    Console.WriteLine("Использование: LogHound.Cli <путь_к_файлу>");
}

static void PrintFileNotFound(string filePath)
{
    Console.WriteLine($"Ошибка: файл не найден: {filePath}");
}

static bool TryParseFile(string filePath)
{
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
