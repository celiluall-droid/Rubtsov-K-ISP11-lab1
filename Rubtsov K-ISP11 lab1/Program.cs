using System;
using System.Collections.Generic;

class Program
{
    // Константы для настройки
    private const int HistorySize = 5;
    private const string ExitCommand = "7";

    // Перечисление операций
    private enum Operation
    {
        Add = 1,
        Subtract,
        Multiply,
        Divide,
        Modulo,
        Power
    }

    static void Main()
    {
        var history = new Queue<string>();

        while (true)
        {
            int firstNumber = GetIntegerFromUser("Введите первое число: ");
            int secondNumber = GetIntegerFromUser("Введите второе число: ");

            while (true)
            {
                DisplayMenu();

                string input = Console.ReadLine();

                if (input == ExitCommand)
                {
                    Console.WriteLine("Выход из программы.");
                    return;
                }

                // Пытаемся преобразовать ввод в номер операции
                if (!int.TryParse(input, out int operationCode) ||
                    !Enum.IsDefined(typeof(Operation), operationCode))
                {
                    Console.WriteLine("Неверный выбор. Пожалуйста, выберите от 1 до 7.");
                    continue;
                }

                Operation op = (Operation)operationCode;

                // Вычисление с проверкой на ошибки
                if (!TryCompute(firstNumber, secondNumber, op, out int result, out string errorMessage))
                {
                    Console.WriteLine(errorMessage);
                    continue;
                }

                // Формируем запись с меткой времени
                string symbol = GetOperationSymbol(op);
                string entry = $"{DateTime.Now:HH:mm:ss} {firstNumber} {symbol} {secondNumber} = {result}";

                // Храним только последние HistorySize записей
                if (history.Count == HistorySize)
                    history.Dequeue();
                history.Enqueue(entry);

                Console.WriteLine($"Результат: {entry}");

                // Вывод истории
                Console.WriteLine(history.Count > 0
                    ? "\nИстория последних операций:"
                    : "\nИстория пуста.");
                foreach (string record in history)
                    Console.WriteLine(record);

                break; // возврат к вводу новых чисел
            }
        }
    }

    // Отображение меню
    private static void DisplayMenu()
    {
        Console.WriteLine("\nВыберите операцию:");
        Console.WriteLine("1 - Сложение");
        Console.WriteLine("2 - Вычитание");
        Console.WriteLine("3 - Умножение");
        Console.WriteLine("4 - Деление");
        Console.WriteLine("5 - Остаток от деления");
        Console.WriteLine("6 - Возведение в степень");
        Console.WriteLine("7 - Выход");
    }

    // Попытка выполнить операцию; возвращает false при ошибке
    private static bool TryCompute(int a, int b, Operation op, out int result, out string errorMessage)
    {
        result = 0;
        errorMessage = null;

        switch (op)
        {
            case Operation.Add:
                result = a + b;
                break;
            case Operation.Subtract:
                result = a - b;
                break;
            case Operation.Multiply:
                result = a * b;
                break;
            case Operation.Divide:
                if (b == 0)
                {
                    errorMessage = "Ошибка: деление на ноль невозможно!";
                    return false;
                }
                result = a / b; // целочисленное деление
                break;
            case Operation.Modulo:
                if (b == 0)
                {
                    errorMessage = "Ошибка: деление на ноль невозможно!";
                    return false;
                }
                result = a % b;
                break;
            case Operation.Power:
                if (b < 0)
                {
                    errorMessage = "Ошибка: отрицательная степень не поддерживается.";
                    return false;
                }
                result = (int)Math.Pow(a, b);
                break;
            default:
                errorMessage = "Неизвестная операция.";
                return false;
        }

        return true;
    }

    // Символ операции для отображения
    private static string GetOperationSymbol(Operation op) => op switch
    {
        Operation.Add => "+",
        Operation.Subtract => "-",
        Operation.Multiply => "*",
        Operation.Divide => "/",
        Operation.Modulo => "%",
        Operation.Power => "^",
        _ => "?"
    };

    // Безопасный ввод целого числа
    private static int GetIntegerFromUser(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int number))
                return number;
            Console.WriteLine("Ошибка: нужно ввести целое число. Попробуйте снова.");
        }
    }
}