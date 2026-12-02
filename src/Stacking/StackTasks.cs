using System.Globalization;

namespace Stacking;

public static class StackTasks
{
    private const string OpeningBrackets = "([{";
    private const string ClosingBrackets = ")]}";

    /// <summary>
    /// Определение палиндрома
    /// </summary>
    /// <param name="text">текст</param>
    /// <returns>Является ли он палиндромом?</returns>
    public static bool IsPalindrome(string text)
    {
        var cleanChars = new char[text.Length];
        int len = 0;
        
        foreach (var c in text.ToLower().Where(char.IsLetterOrDigit))
            cleanChars[len++] = c;

        IMyStack<char> stack = new ArrayStack<char>();
        
        for (int i = 0; i < len; i++)
            stack.Push(cleanChars[i]);
        
        for (int i = 0; i < len; i++)
            if (cleanChars[i] != stack.Pop())
                return false;
        
        return true;
    }

    /// <summary>
    /// Вычисление выражения в польской инверсной записи
    /// </summary>
    /// <param name="rpnExpression">Выражение в польской инверсной записи</param>
    /// <returns>Результат вычисления</returns>
    /// <exception cref="DivideByZeroException">Деление на 0</exception>
    /// <exception cref="ArgumentException">Неизвестный оператор</exception>
    public static double EvaluateRPN(string rpnExpression)
    {
        IMyStack<double> stack = new ArrayStack<double>();
        
        string[] tokens = rpnExpression.Split([' '], StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var token in tokens)
            if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                stack.Push(number);
            else
            {
                double b = stack.Pop();
                double a = stack.Pop();
                stack.Push(ApplyOperator(a, b, token));
            }
        
        return stack.Pop();
    }

    public static bool AreBracketsBalanced(string text)
    {
        IMyStack<char> stack = new ArrayStack<char>();

        foreach (char symbol in text)
        {
            int opening = OpeningBrackets.IndexOf(symbol);

            if (opening >= 0)
            {
                stack.Push(symbol);
                continue;
            }

            int closing = ClosingBrackets.IndexOf(symbol);

            if (closing < 0)
                continue;

            if (stack.IsEmpty() || stack.Pop() != OpeningBrackets[closing])
                return false;
        }

        return stack.IsEmpty();
    }

    public static double EvaluatePrefix(string prefixExpression)
    {
        string[] tokens = prefixExpression.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);

        if (tokens.Length == 0)
            throw new ArgumentException("Пустое выражение.");

        IMyStack<double> stack = new ArrayStack<double>();

        for (int i = tokens.Length - 1; i >= 0; i--)
        {
            string token = tokens[i];

            if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
            {
                stack.Push(number);
                continue;
            }

            double left = stack.Pop();
            double right = stack.Pop();
            stack.Push(ApplyOperator(left, right, token));
        }

        return stack.Pop();
    }

    public static string InfixToPostfix(string infixExpression)
    {
        List<string> postfix = ConvertToPostfix(TokenizeExpression(infixExpression));
        return string.Join(' ', postfix);
    }

    public static double EvaluateInfix(string infixExpression)
    {
        List<string> postfix = ConvertToPostfix(TokenizeExpression(infixExpression));
        return EvaluatePostfix(postfix);
    }

    private static double EvaluatePostfix(IReadOnlyList<string> tokens)
    {
        IMyStack<double> stack = new ArrayStack<double>();

        foreach (string token in tokens)
        {
            if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
            {
                stack.Push(number);
                continue;
            }

            if (token == "u")
            {
                stack.Push(-stack.Pop());
                continue;
            }

            double right = stack.Pop();
            double left = stack.Pop();
            stack.Push(ApplyOperator(left, right, token));
        }

        return stack.Pop();
    }

    private static List<string> ConvertToPostfix(IReadOnlyList<string> tokens)
    {
        List<string> output = [];
        IMyStack<string> operators = new ArrayStack<string>();
        bool expectOperand = true;

        foreach (string token in tokens)
        {
            if (IsNumber(token))
            {
                output.Add(token);
                expectOperand = false;
                continue;
            }

            if (token == "(")
            {
                operators.Push(token);
                expectOperand = true;
                continue;
            }

            if (token == ")")
            {
                while (!operators.IsEmpty() && operators.Peek() != "(")
                    output.Add(operators.Pop());

                if (operators.IsEmpty())
                    throw new ArgumentException("Несогласованные скобки.");

                operators.Pop();
                expectOperand = false;
                continue;
            }

            string operation = token == "-" && expectOperand ? "u"
                : token == "+" && expectOperand ? string.Empty
                : token;

            if (operation.Length == 0)
                continue;

            while (!operators.IsEmpty() && operators.Peek() != "(" &&
                   (Precedence(operators.Peek()) > Precedence(operation) ||
                    (Precedence(operators.Peek()) == Precedence(operation) && !IsRightAssociative(operation))))
            {
                output.Add(operators.Pop());
            }

            operators.Push(operation);
            expectOperand = true;
        }

        while (!operators.IsEmpty())
        {
            string operation = operators.Pop();

            if (operation == "(")
                throw new ArgumentException("Несогласованные скобки.");

            output.Add(operation);
        }

        return output;
    }

    private static List<string> TokenizeExpression(string expression)
    {
        List<string> tokens = [];
        int index = 0;

        while (index < expression.Length)
        {
            char symbol = expression[index];

            if (char.IsWhiteSpace(symbol))
            {
                index++;
                continue;
            }

            if (char.IsDigit(symbol) || symbol == '.')
            {
                int start = index;

                while (index < expression.Length && (char.IsDigit(expression[index]) || expression[index] == '.'))
                    index++;

                tokens.Add(expression[start..index]);
                continue;
            }

            if (symbol is '+' or '-' or '*' or '/' or '^' or '(' or ')')
            {
                tokens.Add(symbol.ToString());
                index++;
                continue;
            }

            throw new ArgumentException($"Недопустимый символ в выражении: '{symbol}'.");
        }

        return tokens;
    }

    private static bool IsNumber(string token) =>
        double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

    private static int Precedence(string operation) => operation switch
    {
        "^" => 4,
        "u" => 3,
        "*" or "/" => 2,
        "+" or "-" => 1,
        _ => 0
    };

    private static bool IsRightAssociative(string operation) => operation is "^" or "u";

    private static double ApplyOperator(double left, double right, string operation) => operation switch
    {
        "+" => left + right,
        "-" => left - right,
        "*" => left * right,
        "/" => right != 0 ? left / right : throw new DivideByZeroException("Деление на ноль"),
        "^" => Math.Pow(left, right),
        _ => throw new ArgumentException($"Неизвестный оператор: {operation}")
    };
}
