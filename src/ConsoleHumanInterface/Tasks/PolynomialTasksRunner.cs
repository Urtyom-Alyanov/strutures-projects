using System.Globalization;
using DataStructures.Polynomials;

namespace ConsoleHumanInterface.Tasks;

internal static class PolynomialTasksRunner
{
    public static void RunArithmetic()
    {
        Polynomial left = ReadPolynomial("Введите коэффициенты первого многочлена от свободного члена к старшей степени: ");
        Polynomial right = ReadPolynomial("Введите коэффициенты второго многочлена от свободного члена к старшей степени: ");

        Console.WriteLine($"P(x) = {left}");
        Console.WriteLine($"Q(x) = {right}");
        Console.WriteLine($"P + Q = {left + right}");
        Console.WriteLine($"P - Q = {left - right}");
        Console.WriteLine($"P * Q = {left * right}");

        if (right.IsZero)
        {
            Console.WriteLine("Деление на нулевой многочлен невозможно.");
            return;
        }

        Polynomial quotient = left.DivideWithRemainder(right, out Polynomial remainder);
        Console.WriteLine($"P / Q = {quotient}");
        Console.WriteLine($"Остаток = {remainder}");
        Console.WriteLine(remainder.IsZero ? "Деление без остатка." : "Деление с остатком.");
    }

    private static Polynomial ReadPolynomial(string prompt)
    {
        while (true)
        {
            string line = ConsoleInput.ReadLine(prompt);
            string[] parts = line.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                Console.WriteLine("Введите хотя бы один коэффициент.");
                continue;
            }

            double[] coefficients = new double[parts.Length];
            bool parsed = true;

            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out coefficients[i]))
                {
                    parsed = false;
                    break;
                }
            }

            if (parsed)
                return new Polynomial(coefficients);

            Console.WriteLine("Коэффициенты должны быть числами. Используйте точку как десятичный разделитель.");
        }
    }
}
