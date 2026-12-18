using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

string dataDirectory = "data";
Directory.CreateDirectory(dataDirectory);

string validJson = "{\"анна\": 80, \"борис\": 90}";
Dictionary<string, int> fixedObject =
    JsonSerializer.Deserialize<Dictionary<string, int>>(validJson)
    ?? throw new JsonException("Ожидается объект");
Console.WriteLine($"Пар в объекте: {fixedObject.Count}");

Dictionary<string, int> resultsExample = new Dictionary<string, int>
{
    { "анна", 80 },
    { "борис", 90 }
};

string serializedJson = JsonSerializer.Serialize(
    resultsExample, new JsonSerializerOptions { WriteIndented = true });
Console.WriteLine(serializedJson);

Dictionary<string, int> restoredFromExample =
    JsonSerializer.Deserialize<Dictionary<string, int>>(serializedJson)
    ?? throw new JsonException("Ожидается объект");
Console.WriteLine($"Восстановлено пар: {restoredFromExample.Count}");
Console.WriteLine();

string damagedPath = Path.Combine(dataDirectory, "damaged-example.json");
File.WriteAllText(damagedPath, "{\"анна\":80,}", Encoding.UTF8);

Dictionary<string, int> loaded;

try
{
    loaded = LoadResults(damagedPath);
    SaveResults(damagedPath, loaded);
}
catch (JsonException)
{
    Console.WriteLine("Ошибка JSON: журнал не изменён");
    return;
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
