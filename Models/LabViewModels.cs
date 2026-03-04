namespace PSSIPCard.Models;

// Задание 2 - Работа с переменными и константами
public class Task2ViewModel
{
    public int NotebookCount { get; set; }
    public decimal NotebookPrice { get; set; }
    public decimal CoverPrice { get; set; }
    public decimal TotalNotebooksCost { get; set; }
    public decimal TotalCoversCost { get; set; }
    public decimal TotalCost { get; set; }
}

// Задание 3 - Работа с циклами
public class Task3ViewModel
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public int VariantNumber { get; set; }
    public int RepeatCount { get; set; }
    public List<string> Lines { get; set; } = new();
}

// Задание 4 - Работа с массивами
public class Task4ViewModel
{
    public Dictionary<string, decimal> Students { get; set; } = new();
    public decimal TotalScholarship { get; set; }
}

// Задание 5 - Работа со строками
public class Task5ViewModel
{
    public string S1 { get; set; } = string.Empty;
    public string S2 { get; set; } = string.Empty;
    public int S2Length { get; set; }
    public bool ContainsGrodno { get; set; }
    public int N { get; set; }
    public char NthChar { get; set; }
    public int NthCharAsciiCode { get; set; }
}

// Задание 6 - Пользовательская функция
public class Task6ViewModel
{
    public double A { get; set; }
    public double B { get; set; }
    public double C { get; set; }
    public double X { get; set; }
    public double? Result { get; set; }
    public string? ErrorMessage { get; set; }
}

// Задание 1 - объединение заданий (include)
public class Task1ViewModel
{
    public Task2ViewModel Task2 { get; set; } = new();
    public Task3ViewModel Task3 { get; set; } = new();
}

