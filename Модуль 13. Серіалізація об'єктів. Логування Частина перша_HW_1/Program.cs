using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Xml.Serialization;
using Модуль_13._Серіалізація_об_єктів._Логування_Частина_перша_HW_1;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

//Console.WriteLine("=== Робота з масивом дробів ===\n");

//// ------------------------------------------------------------
//// 1. Введення масиву дробів з клавіатури
//// ------------------------------------------------------------
//Console.Write("Введіть кількість дробів: ");
//int n = int.Parse(Console.ReadLine() ?? "0");

//var fractions = new List<Fraction>();

//for (int i = 0; i < n; i++)
//{
//    Console.WriteLine($"\nДріб №{i + 1}:");
//    Console.Write("  Чисельник: ");
//    int num = int.Parse(Console.ReadLine() ?? "0");

//    int den;
//    while (true)
//    {
//        Console.Write("  Знаменник: ");
//        den = int.Parse(Console.ReadLine() ?? "1");
//        if (den != 0) break;
//        Console.WriteLine("  ! Знаменник не може бути 0. Спробуйте ще раз.");
//    }

//    fractions.Add(new Fraction { Numerator = num, Denominator = den });
//}

//Console.WriteLine("\nВведений масив дробів:");
//for (int i = 0; i < fractions.Count; i++)
//    Console.WriteLine($"  [{i}] {fractions[i]}  (≈ {fractions[i].Value:F4})");

//// ------------------------------------------------------------
//// 2. Серіалізація масиву в JSON
//// ------------------------------------------------------------
//string dir = "data";
//Directory.CreateDirectory(dir);
//string jsonPath = Path.Combine(dir, "fractions.json");

//var options = new JsonSerializerOptions
//{
//    WriteIndented = true,                                 
//    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping 
//};

//string json = JsonSerializer.Serialize(fractions, options);

//Console.WriteLine("\n--- Серіалізований JSON ---");
//Console.WriteLine(json);

//// ------------------------------------------------------------
//// 3. Збереження серіалізованого масиву у файл
//// ------------------------------------------------------------
//File.WriteAllText(jsonPath, json);
//Console.WriteLine($"\nФайл збережено: {jsonPath}");

//// ------------------------------------------------------------
//// 4. Завантаження з файлу + десеріалізація
//// ------------------------------------------------------------
//string loadedJson = File.ReadAllText(jsonPath);
//var loadedFractions = JsonSerializer.Deserialize<List<Fraction>>(loadedJson)
//                      ?? new List<Fraction>();

//Console.WriteLine("\n--- Десеріалізований масив (з файлу) ---");
//for (int i = 0; i < loadedFractions.Count; i++)
//    Console.WriteLine($"  [{i}] {loadedFractions[i]}  (≈ {loadedFractions[i].Value:F4})");

Console.WriteLine("=== Робота з журналом (зі статтями) ===\n");

// ------------------------------------------------------------
// 1. Введення масиву журналів
// ------------------------------------------------------------
Console.Write("Скільки журналів додати? ");
int journalCount = int.TryParse(Console.ReadLine(), out int jc) && jc > 0 ? jc : 1;

var journals = new List<Journal>();

for (int j = 0; j < journalCount; j++)
{
    Console.WriteLine($"\n========== ЖУРНАЛ №{j + 1} ==========");

    var journal = new Journal();

    Console.Write("Назва журналу: ");
    journal.Name = Console.ReadLine() ?? "";

    Console.Write("Видавництво: ");
    journal.Publisher = Console.ReadLine() ?? "";

    while (true)
    {
        Console.Write("Дата випуску (дд.мм.рррр): ");
        string? dateStr = Console.ReadLine();
        if (DateTime.TryParseExact(dateStr, "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
        {
            journal.ReleaseDate = dt;
            break;
        }
        Console.WriteLine("  ! Невірний формат дати.");
    }

    while (true)
    {
        Console.Write("Кількість сторінок: ");
        if (int.TryParse(Console.ReadLine(), out int p) && p > 0)
        {
            journal.Pages = p;
            break;
        }
        Console.WriteLine("  ! Введіть додатне число.");
    }

    // --- Статті цього журналу ---
    Console.Write("Скільки статей у журналі? ");
    int articleCount = int.TryParse(Console.ReadLine(), out int ac) && ac >= 0 ? ac : 0;

    for (int i = 0; i < articleCount; i++)
    {
        Console.WriteLine($"\n  Стаття №{i + 1}:");
        var article = new Article();

        Console.Write("  Назва: ");
        article.Title = Console.ReadLine() ?? "";

        while (true)
        {
            Console.Write("  Кількість символів: ");
            if (int.TryParse(Console.ReadLine(), out int chars) && chars >= 0)
            {
                article.CharCount = chars;
                break;
            }
            Console.WriteLine("  ! Введіть невід'ємне число.");
        }

        Console.Write("  Анонс: ");
        article.Announcement = Console.ReadLine() ?? "";

        journal.Articles.Add(article);
    }

    journals.Add(journal);
}

// ------------------------------------------------------------
// 2. Виведення всіх журналів
// ------------------------------------------------------------
Console.WriteLine("\n\n========== ВВЕДЕНИЙ МАСИВ ЖУРНАЛІВ ==========");
for (int i = 0; i < journals.Count; i++)
{
    Console.WriteLine($"\n--- Журнал [{i + 1}] ---");
    Console.WriteLine(journals[i]);
}

// ------------------------------------------------------------
// 3. Серіалізація масиву в JSON
// ------------------------------------------------------------
var options = new JsonSerializerOptions
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

string json = JsonSerializer.Serialize(journals, options);

Console.WriteLine("\n\n========== СЕРІАЛІЗОВАНИЙ JSON ==========");
Console.WriteLine(json);

// ------------------------------------------------------------
// 4. Збереження у файл
// ------------------------------------------------------------
string dir = "data";
Directory.CreateDirectory(dir);
string jsonPath = Path.Combine(dir, "journals.json");

File.WriteAllText(jsonPath, json);
Console.WriteLine($"\nФайл збережено: {jsonPath}");

// ------------------------------------------------------------
// 5. Завантаження + десеріалізація
// ------------------------------------------------------------
string loadedJson = File.ReadAllText(jsonPath);
var loadedJournals = JsonSerializer.Deserialize<List<Journal>>(loadedJson)
                     ?? new List<Journal>();

Console.WriteLine("\n\n========== ДЕСЕРІАЛІЗОВАНИЙ МАСИВ (з файлу) ==========");
for (int i = 0; i < loadedJournals.Count; i++)
{
    Console.WriteLine($"\n--- Журнал [{i + 1}] ---");
    Console.WriteLine(loadedJournals[i]);
}
