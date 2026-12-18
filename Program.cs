using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

// string dataDirectory = "data";
// Directory.CreateDirectory(dataDirectory);

// string validJson = "{\"анна\": 80, \"борис\": 90}";
// Dictionary<string, int> fixedObject =
//     JsonSerializer.Deserialize<Dictionary<string, int>>(validJson)
//     ?? throw new JsonException("Ожидается объект");
// Console.WriteLine($"Пар в объекте: {fixedObject.Count}");

// Dictionary<string, int> resultsExample = new Dictionary<string, int>
// {
//     { "анна", 80 },
//     { "борис", 90 }
// };

// string serializedJson = JsonSerializer.Serialize(
//     resultsExample, new JsonSerializerOptions { WriteIndented = true });
// Console.WriteLine(serializedJson);

// Dictionary<string, int> restoredFromExample =
//     JsonSerializer.Deserialize<Dictionary<string, int>>(serializedJson)
//     ?? throw new JsonException("Ожидается объект");
// Console.WriteLine($"Восстановлено пар: {restoredFromExample.Count}");
// Console.WriteLine();

// string damagedPath = Path.Combine(dataDirectory, "damaged-example.json");
// File.WriteAllText(damagedPath, "{\"анна\":80,}", Encoding.UTF8);

// Dictionary<string, int> loaded;

// try
// {
//     loaded = LoadResults(damagedPath);
//     SaveResults(damagedPath, loaded);
// }
// catch (JsonException)
// {
//     Console.WriteLine("Ошибка JSON: журнал не изменён");
//     return;
// }

// void SaveResults(string path, Dictionary<string, int> results)
// {
//     JsonSerializerOptions options = new JsonSerializerOptions
//     {
//         WriteIndented = true
//     };

//     string json = JsonSerializer.Serialize(results, options);
//     File.WriteAllText(path, json, Encoding.UTF8);
// }

// Dictionary<string, int> LoadResults(string path)
// {
//     string json = File.ReadAllText(path, Encoding.UTF8);

//     Dictionary<string, int> results =
//         JsonSerializer.Deserialize<Dictionary<string, int>>(json)
//         ?? throw new JsonException("Ожидается объект результатов, а не null");

//     foreach (KeyValuePair<string, int> entry in results)
//     {
//         if (entry.Key.Length == 0 ||
//             entry.Key != entry.Key.Trim().ToLowerInvariant() ||
//             entry.Value < 0 || entry.Value > 100)
//         {
//             throw new InvalidDataException("Недопустимое имя или результат в журнале");
//         }
//     }

//     return results;
// }

string dataDirectory = "data";
string path = Path.Combine(dataDirectory, "results.json");

try
{
    Directory.CreateDirectory(dataDirectory);
    Dictionary<string, int> results;

    try
    {
        results = LoadResults(path);
    }
    catch (FileNotFoundException)
    {
        results = new Dictionary<string, int>();
        Console.WriteLine("Файл журнала отсутствует. Создан новый журнал в памяти");
    }

    Console.WriteLine($"Загружено участников: {results.Count}");
    PrintResults(results);
    Console.WriteLine();

    Console.Write("Введите имя для добавления или обновления: ");
    string nameToAdd = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    int score = ReadScore();

    if (results.ContainsKey(nameToAdd))
    {
        results[nameToAdd] = score;
        Console.WriteLine("Результат обновлён");
    }
    else
    {
        results[nameToAdd] = score;
        Console.WriteLine("Участник добавлен");
    }

    Console.Write("Введите имя для удаления: ");
    string nameToRemove = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (results.Remove(nameToRemove))
    {
        Console.WriteLine("Участник удалён");
    }
    else
    {
        Console.WriteLine("Участник не найден");
    }

    Console.Write("Введите имя для поиска: ");
    string nameToSearch = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
    if (results.TryGetValue(nameToSearch, out int foundScore))
    {
        Console.WriteLine($"Результат: {foundScore}");
    }
    else
    {
        Console.WriteLine("Участник не найден");
    }

    Console.WriteLine();
    SaveResults(path, results);
    Dictionary<string, int> restored = LoadResults(path);

    Console.WriteLine(">>> Журнал после чтения из файла <<<");
    Console.WriteLine($"Количество участников: {restored.Count}");
    PrintResults(restored);
    Console.WriteLine($"Журнал сохранён: {Path.GetFullPath(path)}");
    Console.WriteLine();
    Console.WriteLine(">>> Самостоятельное задание: экспорт списка имён <<<");
    string namesPath = Path.Combine(dataDirectory, "names.json");
    List<string> names = GetParticipantNames(restored);

    string namesJson = JsonSerializer.Serialize(names, new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(namesPath, namesJson, Encoding.UTF8);

    string loadedNamesJson = File.ReadAllText(namesPath, Encoding.UTF8);
    List<string> restoredNames = JsonSerializer.Deserialize<List<string>>(loadedNamesJson)
        ?? throw new JsonException("Ожидается массив имён");

    Console.WriteLine($"Количество имён: {restoredNames.Count}");
    Console.WriteLine($"Список имён сохранён: {Path.GetFullPath(namesPath)}");

}
catch (JsonException)
{
    Console.WriteLine("Ошибка JSON: проверьте содержимое журнала");
}
catch (InvalidDataException)
{
    Console.WriteLine("Недопустимые данные журнала: проверьте имена и диапазон 0–100");
}
catch (FileNotFoundException)
{
    Console.WriteLine("Файл не найден при повторном чтении журнала");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Нет доступа к файлу или папке");
}
catch (IOException)
{
    Console.WriteLine("Ошибка чтения или записи файла");
}

void SaveResults(string path, Dictionary<string, int> results)
{
    JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true
    };

    string json = JsonSerializer.Serialize(results, options);
    File.WriteAllText(path, json, Encoding.UTF8);
}

Dictionary<string, int> LoadResults(string path)
{
    string json = File.ReadAllText(path, Encoding.UTF8);

    Dictionary<string, int> results =
        JsonSerializer.Deserialize<Dictionary<string, int>>(json)
        ?? throw new JsonException("Ожидается объект результатов, а не null");

    foreach (KeyValuePair<string, int> entry in results)
    {
        if (entry.Key.Length == 0 ||
            entry.Key != entry.Key.Trim().ToLowerInvariant() ||
            entry.Value < 0 || entry.Value > 100)
        {
            throw new InvalidDataException("Недопустимое имя или результат в журнале");
        }
    }

    return results;
}

int ReadScore()
{
    while (true)
    {
        Console.Write("Введите результат (0–100): ");
        string input = Console.ReadLine() ?? "";

        if (int.TryParse(input, out int score) && score >= 0 && score <= 100)
        {
            return score;
        }

        Console.WriteLine("Введите целое число от 0 до 100");
    }
}

void PrintResults(Dictionary<string, int> results)
{
    if (results.Count == 0)
    {
        Console.WriteLine("Журнал пуст");
        return;
    }

    foreach (KeyValuePair<string, int> entry in results)
    {
        Console.WriteLine($"{entry.Key}: {entry.Value}");
    }
}

List<string> GetParticipantNames(Dictionary<string, int> results)
{
    List<string> names = new List<string>();
    foreach (KeyValuePair<string, int> entry in results)
    {
        names.Add(entry.Key);
    }
    return names;
}
