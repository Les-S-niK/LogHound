using LogHound.Generator;

if (args.Length < 2 || args.Length > 3)
{
    PrintUsage();
    return 1;
}

string filePath = args[0];

if (!int.TryParse(args[1], out int count) || count < 17)
{
    Console.WriteLine("Ошибка: количество строк должно быть не меньше 17.");
    return 1;
}

int? seed = null;

if (args.Length == 3)
{
    if (!int.TryParse(args[2], out int seedValue))
    {
        Console.WriteLine("Ошибка: seed должен быть целым числом.");
        return 1;
    }

    seed = seedValue;
}

try
{
    IReadOnlyList<string> lines = LogFileGenerator.Generate(count, seed);

    File.WriteAllLines(filePath, lines);

    Console.WriteLine($"Файл успешно создан: {filePath}");
    Console.WriteLine($"Количество строк: {lines.Count}");
}
catch (ArgumentException)
{
    Console.WriteLine("Ошибка: некорректный путь к файлу.");
    return 1;
}
catch (IOException)
{
    Console.WriteLine("Ошибка: не удалось записать файл.");
    return 1;
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Ошибка: нет доступа для записи файла.");
    return 1;
}

return 0;

static void PrintUsage()
{
    Console.WriteLine("Использование:");
    Console.WriteLine("LogHound.Generator <путь> <количество_строк> [seed]");
}
