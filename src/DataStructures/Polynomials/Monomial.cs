using System.Globalization;
using System.Text;

namespace DataStructures.Polynomials;

public sealed class Monomial : IEquatable<Monomial>
{
    private const double Epsilon = 1e-12;

    private readonly SortedDictionary<char, int> _powers;

    public Monomial(double coefficient)
        : this(coefficient, [])
    {
    }

    public Monomial(double coefficient, params (char Variable, int Power)[] powers)
    {
        ArgumentNullException.ThrowIfNull(powers);
        Coefficient = coefficient;
        _powers = [];

        foreach ((char variable, int power) in powers)
        {
            if (power < 0)
                throw new ArgumentOutOfRangeException(nameof(powers), "Степень переменной не может быть отрицательной.");

            if (power == 0)
                continue;

            if (!char.IsLetter(variable))
                throw new ArgumentException($"Недопустимое имя переменной: '{variable}'.", nameof(powers));

            _powers[variable] = _powers.GetValueOrDefault(variable) + power;
        }
    }

    public double Coefficient { get; }

    public bool IsZero => Math.Abs(Coefficient) < Epsilon;

    public int TotalDegree => _powers.Values.Sum();

    public IReadOnlyDictionary<char, int> Powers => _powers;

    public int this[char variable] => _powers.GetValueOrDefault(variable);

    public static Monomial operator *(Monomial left, Monomial right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        SortedDictionary<char, int> powers = new(left._powers);

        foreach ((char variable, int power) in right._powers)
            powers[variable] = powers.GetValueOrDefault(variable) + power;

        return new Monomial(left.Coefficient * right.Coefficient, powers.Select(p => (p.Key, p.Value)).ToArray());
    }

    public static Monomial operator *(Monomial monomial, double scalar)
    {
        ArgumentNullException.ThrowIfNull(monomial);
        return new Monomial(monomial.Coefficient * scalar, monomial._powers.Select(p => (p.Key, p.Value)).ToArray());
    }

    public static Monomial operator *(double scalar, Monomial monomial) => monomial * scalar;

    public static Monomial operator -(Monomial monomial)
    {
        ArgumentNullException.ThrowIfNull(monomial);
        return monomial * -1.0;
    }

    public double Evaluate(IReadOnlyDictionary<char, double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        double result = Coefficient;

        foreach ((char variable, int power) in _powers)
        {
            double value = values.GetValueOrDefault(variable, 1.0);
            result *= Math.Pow(value, power);
        }

        return result;
    }

    public bool Equals(Monomial? other)
    {
        if (other is null)
            return false;

        if (Math.Abs(Coefficient - other.Coefficient) >= Epsilon)
            return false;

        if (_powers.Count != other._powers.Count)
            return false;

        foreach ((char variable, int power) in _powers)
        {
            if (other._powers.GetValueOrDefault(variable) != power)
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj) => obj is Monomial other && Equals(other);

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(Math.Round(Coefficient, 9));

        foreach ((char variable, int power) in _powers)
        {
            hash.Add(variable);
            hash.Add(power);
        }

        return hash.ToHashCode();
    }

    public override string ToString()
    {
        StringBuilder builder = new();

        bool hasVariables = _powers.Count > 0;

        if (!hasVariables)
            return Coefficient.ToString("0.####", CultureInfo.InvariantCulture);

        if (Math.Abs(Coefficient - 1.0) >= Epsilon)
            builder.Append(Coefficient.ToString("0.####", CultureInfo.InvariantCulture));

        foreach ((char variable, int power) in _powers)
        {
            builder.Append(variable);

            if (power > 1)
                builder.Append('^').Append(power);
        }

        return builder.ToString();
    }
}
