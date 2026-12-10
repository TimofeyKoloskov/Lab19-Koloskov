// string text = "Код 2026";
// Console.WriteLine(text.Length);
// Console.WriteLine(text[0]);
// Console.WriteLine(text[text.Length - 1]);

// if (text.Length > 0)
// {
//     Console.WriteLine($"Первый символ: {text[0]}");
// }

// foreach (char symbol in text)
// {
//     Console.WriteLine(symbol);
// }

// for (int i = 0; i < text.Length; i++)
// {
//     Console.WriteLine($"{i}: {text[i]}");
// }

// int CountCharacter(string text, char target)
// {
//     int count = 0;

//     foreach (char symbol in text)
//     {
//         if (symbol == target)
//         {
//             count++;
//         }
//     }

//     return count;
// }

// Console.WriteLine(CountCharacter("мама", 'м'));
// Console.WriteLine(CountCharacter("Код 2026", ' '));
// Console.WriteLine(CountCharacter("", 'а'));
// int CountCharacter(string text, char target)
// {
//     int count = 0;

//         foreach (char symbol in text)
//     {
//         if (symbol == target)
//         {
//             count++;
//         }
//     }


// return count;
// }
// Console.WriteLine(CountCharacter("", 'м'));

// int CountDigits(string text)
// {
//     int count = 0;

//     foreach (char symbol in text)
//     {
//         if (char.IsDigit(symbol))
//         {
//             count++;
//         }
//     }

//     return count;
// }

// int CountLetters(string text)
// {
//     int count = 0;

//     foreach (char symbol in text)
//     {
//         if (char.IsLetter(symbol))
//         {
//             count++;
//         }
//     }

//     return count;
// }

// Console.WriteLine(CountDigits("Код 2026!"));
// Console.WriteLine(CountLetters("Код 2026!"));

// int CountDigits(string text)
// {
//     int count = 0;

//     foreach (char symbol in text)
//     {
//         if (char.IsDigit(symbol))
//         {
//             count += 1;
//         }
//     }

//     return count;
// }

// Console.WriteLine(CountDigits("A2B3"));

// int FindCharacterIndex(string text, char target)
// {
//     for (int i = 0; i < text.Length; i++)
//     {
//         if (text[i] == target)
//         {
//             return i;
//         }
//     }

//     return -1;
// }

// Console.WriteLine(FindCharacterIndex("banana", 'a'));
// Console.WriteLine(FindCharacterIndex("banana", 'b'));
// Console.WriteLine(FindCharacterIndex("banana", 'z'));
// Console.WriteLine(FindCharacterIndex("", 'a'));

// int FindCharacterIndex(string text, char target)
// {
//     int index = -1;

//     for (int i = 0; i < text.Length; i++)
//     {
//         if (text[i] == target)
//         {
//             index = i;
//             break;
//         }
//     }

//     return index;
// }

// Console.WriteLine(FindCharacterIndex("banana", 'a'));

// int CountWords(string text)
// {
//     string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
//     return words.Length;
// }

Console.Write("Введите строку: ");
string text = Console.ReadLine() ?? "";

for (int i = 0; i < text.Length; i++)
{
    Console.WriteLine($"{i}: {text[i]}");
}

int CountLetters(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsLetter(symbol))
        {
            count++;
        }
    }

    return count;
}
int CountDigits(string text)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (char.IsDigit(symbol))
        {
            count++;
        }
    }

    return count;
}

int CountCharacter(string text, char target)
{
    int count = 0;

    foreach (char symbol in text)
    {
        if (symbol == target)
        {
            count++;
        }
    }

    return count;
}

int CountWords(string text)
{
    string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return words.Length;
}

string trimmed = text.Trim();
string upper = text.ToUpper();
string replaced = text.Replace(' ', '_');

Console.Write("Введите один символ для поиска: ");
char target = Convert.ToChar(Console.ReadLine());

int FindCharacterIndex(string text, char target)
{
    for (int i = 0; i < text.Length; i++)
    {
        if (text[i] == target)
        {
           Console.WriteLine($"Первый индекс: {i}");
            return i;
        }
    }
    Console.WriteLine("Символ не найден");
    return -1;
}

Console.WriteLine(">>> Анализ строки <<<");
Console.WriteLine($"Исходная строка: [ {text} ]");
Console.WriteLine($"Длина: {text.Length}");
Console.WriteLine($"Букв: {CountLetters(text)}");
Console.WriteLine($"Цифр: {CountDigits(text)}");
Console.WriteLine($"Пробелов: {CountCharacter(text, ' ')}");
Console.WriteLine($"Слов: {CountWords(text)}");
Console.WriteLine($"Без пробелов по краям: [{trimmed}]");
Console.WriteLine($"Верхний регистр: [ {upper} ]");
Console.WriteLine($"Замена пробелов: [{replaced}]");
FindCharacterIndex(text, target);