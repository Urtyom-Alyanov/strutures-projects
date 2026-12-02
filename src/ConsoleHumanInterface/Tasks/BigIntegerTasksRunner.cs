using DataStructures.Numbers;

namespace ConsoleHumanInterface.Tasks;

internal static class BigIntegerTasksRunner
{
    public static void RunMultiplication()
    {
        BigInteger left = ReadBigInteger("Введите первое большое целое число: ");
        BigInteger right = ReadBigInteger("Введите второе большое целое число: ");

        Console.WriteLine($"{left} * {right} = {left * right}");
    }

    public static void RunDivision()
    {
        BigInteger dividend = ReadBigInteger("Введите делимое: ");
        BigInteger divisor = ReadBigInteger("Введите делитель: ");

        if (divisor == BigInteger.Zero)
        {
            Console.WriteLine("Деление на ноль невозможно.");
            return;
        }

        BigInteger quotient = BigInteger.DivRem(dividend, divisor, out BigInteger remainder);
        Console.WriteLine($"{dividend} / {divisor} = {quotient}");
        Console.WriteLine($"Остаток: {remainder}");
    }

    private static BigInteger ReadBigInteger(string prompt)
    {
        while (true)
        {
            string text = ConsoleInput.ReadLine(prompt);

            if (BigInteger.TryParse(text, out BigInteger? value) && value is not null)
                return value;

            Console.WriteLine("Введите целое число без пробелов и разделителей.");
        }
    }
}
