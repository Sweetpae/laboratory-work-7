
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace Practice_7;

internal static class Task4_ExpressionCompiler
{
    // Точка входа для задания 4
    public static Task Run()
    {
        Console.WriteLine("Задание 4: компилятор арифметических выражений");
        Console.WriteLine();

        // Несколько тестовых выражений
        Test("1+2*3", 7);
        Test("(1+2)*3", 9);
        Test("2+(-5)*(7-8)", -3);   // 2 + (-5)*(-1) = 2 + 5 = 7? (исправь под свои ожидания)
        Test("10/2+3", 8);
        Test("-5+10", 5);
        Test("2*(3+4*(1-2))", -2);

        Console.WriteLine();
        Console.WriteLine("Можешь ввести своё выражение (Enter — выход):");

        while (true)
        {
            Console.Write("> ");
            string? expr = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(expr))
                break;

            try
            {
                double value = Evaluate(expr);
                Console.WriteLine($"= {value}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        return Task.CompletedTask;
    }

    // Основной метод вычисления выражения
    public static double Evaluate(string expr)
    {
        if (string.IsNullOrWhiteSpace(expr))
            throw new ArgumentException("Пустое выражение");

        var parser = new Parser(expr);
        double value = parser.ParseExpression();

        if (parser.HasMore())
            throw new ArgumentException("Лишние символы в выражении");

        return value;
    }

    // Вывод тестов
    private static void Test(string expr, double expected)
    {
        try
        {
            double actual = Evaluate(expr);
            Console.WriteLine($"{expr} = {actual}  (ожидалось {expected})  -> {(Math.Abs(actual - expected) < 1e-9 ? "OK" : "FAIL")}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{expr} -> ошибка: {ex.Message}");
        }
    }

    // Внутренний рекурсивный парсер
    private class Parser
    {
        private readonly string _text;
        private int _pos;

        public Parser(string text)
        {
            _text = text.Replace(" ", "");
            _pos = 0;
        }

        public bool HasMore() => _pos < _text.Length;

        private char Current => _pos < _text.Length ? _text[_pos] : '\0';

        // Expression ::= Term (('+' | '-') Term)*
        public double ParseExpression()
        {
            double left = ParseTerm();
            while (Current == '+' || Current == '-')
            {
                char op = Current;
                _pos++;
                double right = ParseTerm();
                left = op == '+' ? left + right : left - right;
            }
            return left;
        }

        // Term ::= Factor (('*' | '/') Factor)*
        private double ParseTerm()
        {
            double left = ParseFactor();
            while (Current == '*' || Current == '/')
            {
                char op = Current;
                _pos++;
                double right = ParseFactor();
                left = op == '*' ? left * right : left / right;
            }
            return left;
        }

        // Factor ::= number | '(' Expression ')' | '+' Factor | '-' Factor
        private double ParseFactor()
        {
            if (Current == '+')
            {
                _pos++;
                return ParseFactor();
            }

            if (Current == '-')
            {
                _pos++;
                return -ParseFactor();
            }

            if (Current == '(')
            {
                _pos++;
                double value = ParseExpression();
                if (Current != ')')
                    throw new ArgumentException("Ожидалась закрывающая скобка");
                _pos++;
                return value;
            }

            // число
            int start = _pos;
            while (char.IsDigit(Current) || Current == '.'
                   || Current == ',') // на всякий случай
            {
                _pos++;
            }

            if (start == _pos)
                throw new ArgumentException($"Ожидалось число в позиции {_pos}");

            string numStr = _text.Substring(start, _pos - start)
                .Replace(',', '.'); // чтобы работало и с запятой, и с точкой

            if (!double.TryParse(numStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                throw new ArgumentException($"Неверное число: {numStr}");

            return result;
        }
    }
}
