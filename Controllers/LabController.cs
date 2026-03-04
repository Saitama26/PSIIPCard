using Microsoft.AspNetCore.Mvc;
using PSSIPCard.Models;

namespace PSSIPCard.Controllers;

public class LabController : Controller
{
    private const int VariantNumber = 15;

    // =============================================
    // Задание 2 - Работа с переменными и константами
    // Вычисление стоимости покупки (тетради + обложки)
    // =============================================
    private Task2ViewModel CalculateTask2()
    {
        // Объявляем переменные
        int notebookCount = 5;                  // количество тетрадей
        const decimal notebookPrice = 2.50m;    // цена одной тетради (константа)
        const decimal coverPrice = 1.20m;       // цена одной обложки (константа)

        // Количество обложек = количеству тетрадей
        int coverCount = notebookCount;

        // Вычисляем итоговую стоимость
        decimal totalNotebooksCost = notebookCount * notebookPrice;
        decimal totalCoversCost = coverCount * coverPrice;
        decimal totalCost = totalNotebooksCost + totalCoversCost;

        return new Task2ViewModel
        {
            NotebookCount = notebookCount,
            NotebookPrice = notebookPrice,
            CoverPrice = coverPrice,
            TotalNotebooksCost = totalNotebooksCost,
            TotalCoversCost = totalCoversCost,
            TotalCost = totalCost
        };
    }

    public IActionResult Task2()
    {
        var model = CalculateTask2();
        return View(model);
    }

    // =============================================
    // Задание 3 - Работа с операторами организации циклов
    // Вывод Фамилии и Имени n+5 раз (n=15 → 20 раз)
    // =============================================
    private Task3ViewModel CalculateTask3()
    {
        string lastName = "Петько";
        string firstName = "Алексей";
        int n = VariantNumber;
        int repeatCount = n + 5;

        var lines = new List<string>();
        for (int i = 1; i <= repeatCount; i++)
        {
            lines.Add($"{i}. {lastName} {firstName}");
        }

        return new Task3ViewModel
        {
            LastName = lastName,
            FirstName = firstName,
            VariantNumber = n,
            RepeatCount = repeatCount,
            Lines = lines
        };
    }

    public IActionResult Task3()
    {
        var model = CalculateTask3();
        return View(model);
    }

    // =============================================
    // Задание 4 - Работа с массивами
    // Ассоциативный массив студентов со стипендиями
    // =============================================
    public IActionResult Task4()
    {
        // Создаём ассоциативный массив (Dictionary)
        var students = new Dictionary<string, decimal>
        {
            { "Иванов", 200m },
            { "Петров", 340m },
            { "Сидоров", 800m }
        };

        // Подсчитываем суммарную стипендию
        decimal totalScholarship = 0;
        foreach (var kvp in students)
        {
            totalScholarship += kvp.Value;
        }

        var model = new Task4ViewModel
        {
            Students = students,
            TotalScholarship = totalScholarship
        };

        return View(model);
    }

    // =============================================
    // Задание 5 - Работа со строками
    // =============================================
    public IActionResult Task5()
    {
        string s1 = "Я люблю Беларусь";
        string s2 = "Я учусь в Политехническом колледже";

        // 1. Определить длину строки S2
        int s2Length = s2.Length;

        // 2. Определить, встречается ли в строке S1 слово "Гродно"
        bool containsGrodno = s1.Contains("Гродно");

        // 3. Выделить n-ый символ в строке S2 (n=15, индекс = 14)
        int n = VariantNumber;
        char nthChar = s2[n - 1]; // n-й символ (индексация с 1)
        int asciiCode = (int)nthChar;

        var model = new Task5ViewModel
        {
            S1 = s1,
            S2 = s2,
            S2Length = s2Length,
            ContainsGrodno = containsGrodno,
            N = n,
            NthChar = nthChar,
            NthCharAsciiCode = asciiCode
        };

        return View(model);
    }

    // =============================================
    // Задание 6 - Пользовательская функция
    // f(x) = 1 / sqrt(a*x^2 + b*x + c)
    // =============================================

    /// <summary>
    /// Пользовательская функция: 1 / sqrt(a*x^2 + b*x + c)
    /// </summary>
    private static (double? result, string? error) UserFunction(double a, double b, double c, double x)
    {
        double discriminantValue = a * x * x + b * x + c;

        if (discriminantValue < 0)
            return (null, "Выражение под корнем отрицательное. Невозможно вычислить.");

        if (discriminantValue == 0)
            return (null, "Выражение под корнем равно нулю. Деление на ноль невозможно.");

        double result = 1.0 / Math.Sqrt(discriminantValue);
        return (result, null);
    }

    [HttpGet]
    public IActionResult Task6()
    {
        var model = new Task6ViewModel { A = 1, B = 2, C = 3, X = 1 };
        var (result, error) = UserFunction(model.A, model.B, model.C, model.X);
        model.Result = result;
        model.ErrorMessage = error;
        return View(model);
    }

    [HttpPost]
    public IActionResult Task6(Task6ViewModel model)
    {
        var (result, error) = UserFunction(model.A, model.B, model.C, model.X);
        model.Result = result;
        model.ErrorMessage = error;
        return View(model);
    }

    // =============================================
    // Задание 1 - Использование оператора включения (include)
    // Объединение заданий 2 и 3 в одну страницу через partial views
    // =============================================
    public IActionResult Task1()
    {
        var model = new Task1ViewModel
        {
            Task2 = CalculateTask2(),
            Task3 = CalculateTask3()
        };
        return View(model);
    }
}

