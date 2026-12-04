// See https://aka.ms/new-console-template for more information
using LogHound.Core;

if (args.Length == 0)
{
    Console.WriteLine("Ошибка: не указан путь к файлу.");
    Console.WriteLine("Использование: LogHound.Cli <путь_к_файлу>");

    return 1;
}

string filePath = args[0];

if (!File.Exists(filePath))
{
    Console.WriteLine($"Ошибка: файл не найден: {filePath}");
    return 1;
}

int totalLines = 0, parsedLines = 0, unparsedLines = 0;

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
    return 1;
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Ошибка: нет доступа к файлу.");
    return 1;
}

Console.WriteLine($"Всего строк: {totalLines}");
Console.WriteLine($"Разобрано: {parsedLines}");
Console.WriteLine($"Не разобрано: {unparsedLines}");

return 0;
