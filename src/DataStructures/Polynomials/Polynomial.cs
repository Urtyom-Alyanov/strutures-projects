using System.Globalization;
using System.Text;

namespace DataStructures.Polynomials;

public sealed class Polynomial
{
    private const double Epsilon = 1e-12;

    private readonly double[] _coefficients;

    public Polynomial(params double[] coefficients)
    {
        ArgumentNullException.ThrowIfNull(coefficients);
        _coefficients = Normalize(coefficients);
    }

    public Polynomial(IEnumerable<double> coefficients)
        : this(coefficients.ToArray())
    {
    }

    public static Polynomial Zero => new();

    public int Degree => _coefficients.Length - 1;

    public bool IsZero => _coefficients.Length == 0;

    public double LeadingCoefficient => IsZero ? 0.0 : _coefficients[^1];

    public IReadOnlyList<double> Coefficients => _coefficients;

    public double this[int degree]
    {
        get
        {
            if (degree < 0)
                throw new ArgumentOutOfRangeException(nameof(degree));

            return degree < _coefficients.Length ? _coefficients[degree] : 0.0;
        }
    }

    public static Polynomial operator +(Polynomial left, Polynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        int length = Math.Max(left._coefficients.Length, right._coefficients.Length);
        double[] result = new double[length];

        for (int i = 0; i < length; i++)
        {
            double leftValue = i < left._coefficients.Length ? left._coefficients[i] : 0.0;
            double rightValue = i < right._coefficients.Length ? right._coefficients[i] : 0.0;
            result[i] = leftValue + rightValue;
        }

        return new Polynomial(result);
    }

    public static Polynomial operator -(Polynomial left, Polynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left + -right;
    }

    public static Polynomial operator -(Polynomial value)
    {
        ArgumentNullException.ThrowIfNull(value);

        double[] result = new double[value._coefficients.Length];

        for (int i = 0; i < result.Length; i++)
            result[i] = -value._coefficients[i];

        return new Polynomial(result);
    }

    public static Polynomial operator *(Polynomial left, Polynomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.IsZero || right.IsZero)
            return Zero;

        double[] result = new double[left._coefficients.Length + right._coefficients.Length - 1];

        for (int i = 0; i < left._coefficients.Length; i++)
        {
            for (int j = 0; j < right._coefficients.Length; j++)
                result[i + j] += left._coefficients[i] * right._coefficients[j];
        }

        return new Polynomial(result);
    }

    public static Polynomial operator *(Polynomial polynomial, double scalar)
    {
        ArgumentNullException.ThrowIfNull(polynomial);

        if (Math.Abs(scalar) < Epsilon || polynomial.IsZero)
            return Zero;

        double[] result = new double[polynomial._coefficients.Length];

        for (int i = 0; i < result.Length; i++)
            result[i] = polynomial._coefficients[i] * scalar;

        return new Polynomial(result);
    }

    public static Polynomial operator *(double scalar, Polynomial polynomial) => polynomial * scalar;

    public static Polynomial operator /(Polynomial dividend, Polynomial divisor) => dividend.Divide(divisor);

    public static Polynomial operator %(Polynomial dividend, Polynomial divisor)
    {
        dividend.DivideWithRemainder(divisor, out Polynomial remainder);
        return remainder;
    }

    public Polynomial Divide(Polynomial divisor)
    {
        Polynomial quotient = DivideWithRemainder(divisor, out Polynomial remainder);

        if (!remainder.IsZero)
            throw new InvalidOperationException("Деление многочленов выполнено с ненулевым остатком.");

        return quotient;
    }

    public Polynomial DivideWithRemainder(Polynomial divisor, out Polynomial remainder)
    {
        ArgumentNullException.ThrowIfNull(divisor);

        if (divisor.IsZero)
            throw new DivideByZeroException("Деление на нулевой многочлен.");

        if (IsZero)
        {
            remainder = Zero;
            return Zero;
        }

        if (Degree < divisor.Degree)
        {
            remainder = Clone();
            return Zero;
        }

        double[] quotientCoefficients = new double[Degree - divisor.Degree + 1];
        Polynomial current = Clone();

        while (!current.IsZero && current.Degree >= divisor.Degree)
        {
            int shift = current.Degree - divisor.Degree;
            double factor = current.LeadingCoefficient / divisor.LeadingCoefficient;
            quotientCoefficients[shift] += factor;

            double[] subtractionCoefficients = new double[divisor._coefficients.Length + shift];

            for (int i = 0; i < divisor._coefficients.Length; i++)
                subtractionCoefficients[i + shift] = divisor._coefficients[i] * factor;

            current -= new Polynomial(subtractionCoefficients);
        }

        remainder = current;
        return new Polynomial(quotientCoefficients);
    }

    public double Evaluate(double value)
    {
        double result = 0.0;

        for (int i = _coefficients.Length - 1; i >= 0; i--)
            result = result * value + _coefficients[i];

        return result;
    }

    public Polynomial Clone() => new(_coefficients);

    public override string ToString()
    {
        if (IsZero)
            return "0";

        StringBuilder builder = new();

        for (int degree = Degree; degree >= 0; degree--)
        {
            double coefficient = _coefficients[degree];

            if (Math.Abs(coefficient) < Epsilon)
                continue;

            bool negative = coefficient < 0;
            double absolute = Math.Abs(coefficient);

            if (builder.Length > 0)
                builder.Append(negative ? " - " : " + ");
            else if (negative)
                builder.Append('-');

            if (Math.Abs(absolute - 1.0) >= Epsilon || degree == 0)
                builder.Append(absolute.ToString(CultureInfo.InvariantCulture));

            if (degree > 0)
            {
                builder.Append('x');

                if (degree > 1)
                    builder.Append('^').Append(degree);
            }
        }

        return builder.ToString();
    }

    private static double[] Normalize(double[] coefficients)
    {
        int length = coefficients.Length;

        while (length > 0 && Math.Abs(coefficients[length - 1]) < Epsilon)
            length--;

        if (length == coefficients.Length)
            return (double[])coefficients.Clone();

        double[] result = new double[length];
        System.Array.Copy(coefficients, result, length);
        return result;
    }
}
