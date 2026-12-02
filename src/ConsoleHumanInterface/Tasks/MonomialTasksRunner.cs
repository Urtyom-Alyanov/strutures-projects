using System.Globalization;
using DataStructures.Polynomials;

namespace ConsoleHumanInterface.Tasks;

internal static class MonomialTasksRunner
{
    public static void RunMultiply()
    {
        Monomial left = ReadMonomial("Введите первый одночлен (например, 3x^2y): ");
        Monomial right = ReadMonomial("Введите второй одночлен: ");

        Monomial product = left * right;
        Console.WriteLine($"{left} * {right} = {product}");
        Console.WriteLine($"Суммарная степень: {product.TotalDegree}");
    }

    private static Monomial ReadMonomial(string prompt)
    {
        while (true)
        {
            string text = ConsoleInput.ReadLine(prompt).Replace(" ", string.Empty);

            if (TryParse(text, out Monomial? monomial) && monomial is not null)
                return monomial;

            Console.WriteLine("Не удалось разобрать одночлен. Пример: -2x^3y.");
        }
    }

    private static bool TryParse(string text, out Monomial? monomial)
    {
        monomial = null;

        if (string.IsNullOrEmpty(text))
            return false;

        int index = 0;
        int sign = 1;

        if (text[index] == '+' || text[index] == '-')
        {
            sign = text[index] == '-' ? -1 : 1;
            index++;
        }

        int numberStart = index;

        while (index < text.Length && (char.IsDigit(text[index]) || text[index] == '.' || text[index] == ','))
            index++;

        double coefficient = 1.0;

        if (index > numberStart)
        {
            string number = text[numberStart..index].Replace(',', '.');

            if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out coefficient))
                return false;
        }

        List<(char Variable, int Power)> powers = [];

        while (index < text.Length)
        {
            char variable = text[index];

            if (!char.IsLetter(variable))
                return false;

            index++;
            int power = 1;

            if (index < text.Length && text[index] == '^')
            {
                index++;
                int powerStart = index;

                while (index < text.Length && char.IsDigit(text[index]))
                    index++;

                if (index == powerStart || !int.TryParse(text[powerStart..index], out power))
                    return false;
            }

            powers.Add((variable, power));
        }

        monomial = new Monomial(sign * coefficient, powers.ToArray());
        return true;
    }
}
