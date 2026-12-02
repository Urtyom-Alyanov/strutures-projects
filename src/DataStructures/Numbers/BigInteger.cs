using System.Globalization;
using System.Text;

namespace DataStructures.Numbers;

public sealed class BigInteger : IComparable<BigInteger>, IEquatable<BigInteger>
{
    private const uint Base = 1_000_000_000;

    private readonly List<uint> _digits;
    private readonly int _sign;

    private BigInteger(int sign, List<uint> digits)
    {
        while (digits.Count > 0 && digits[^1] == 0)
            digits.RemoveAt(digits.Count - 1);

        if (digits.Count == 0)
        {
            _sign = 0;
            _digits = [];
        }
        else
        {
            _sign = sign;
            _digits = digits;
        }
    }

    public BigInteger(long value)
    {
        if (value == 0)
        {
            _sign = 0;
            _digits = [];
            return;
        }

        _sign = value < 0 ? -1 : 1;
        ulong magnitude = value < 0 ? (ulong)(-(value + 1)) + 1UL : (ulong)value;
        _digits = CreateDigits(magnitude);
    }

    public BigInteger(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        string text = value.Trim();
        if (text.Length == 0)
            throw new FormatException("Пустая строка не является числом.");

        int start = 0;
        int sign = 1;

        if (text[0] == '+' || text[0] == '-')
        {
            sign = text[0] == '-' ? -1 : 1;
            start = 1;
        }

        if (start == text.Length)
            throw new FormatException("Строка не является числом.");

        List<uint> digits = [];
        for (int end = text.Length; end > start; end -= 9)
        {
            int chunkStart = Math.Max(start, end - 9);
            string chunk = text[chunkStart..end];

            if (!uint.TryParse(chunk, NumberStyles.None, CultureInfo.InvariantCulture, out uint block))
                throw new FormatException($"Строка \"{value}\" не является числом.");

            digits.Add(block);
        }

        while (digits.Count > 0 && digits[^1] == 0)
            digits.RemoveAt(digits.Count - 1);

        _digits = digits;
        _sign = digits.Count == 0 ? 0 : sign;
    }

    public static BigInteger Zero => new(0L);

    public static BigInteger One => new(1L);

    public int Sign => _sign;

    public bool IsZero => _sign == 0;

    public bool IsNegative => _sign < 0;

    public static BigInteger Parse(string value) => new(value);

    public static bool TryParse(string? value, out BigInteger? result)
    {
        try
        {
            result = value is null ? null : new BigInteger(value);
            return result is not null;
        }
        catch (FormatException)
        {
            result = null;
            return false;
        }
    }

    public static BigInteger operator +(BigInteger left, BigInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.IsZero)
            return right;

        if (right.IsZero)
            return left;

        if (left._sign == right._sign)
            return new BigInteger(left._sign, AddMagnitudes(left._digits, right._digits));

        int comparison = CompareMagnitude(left._digits, right._digits);
        if (comparison == 0)
            return Zero;

        return comparison > 0
            ? new BigInteger(left._sign, SubtractMagnitudes(left._digits, right._digits))
            : new BigInteger(right._sign, SubtractMagnitudes(right._digits, left._digits));
    }

    public static BigInteger operator -(BigInteger left, BigInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return left + -right;
    }

    public static BigInteger operator -(BigInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.IsZero ? Zero : new BigInteger(-value._sign, new List<uint>(value._digits));
    }

    public static BigInteger operator *(BigInteger left, BigInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        if (left.IsZero || right.IsZero)
            return Zero;

        List<uint> digits = MultiplyMagnitudes(left._digits, right._digits);
        return new BigInteger(left._sign * right._sign, digits);
    }

    public static BigInteger operator /(BigInteger left, BigInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return DivRem(left, right, out _);
    }

    public static BigInteger operator %(BigInteger left, BigInteger right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        DivRem(left, right, out BigInteger remainder);
        return remainder;
    }

    public static BigInteger DivRem(BigInteger dividend, BigInteger divisor, out BigInteger remainder)
    {
        ArgumentNullException.ThrowIfNull(dividend);
        ArgumentNullException.ThrowIfNull(divisor);

        if (divisor.IsZero)
            throw new DivideByZeroException("Деление на ноль.");

        if (dividend.IsZero)
        {
            remainder = Zero;
            return Zero;
        }

        DivideMagnitudes(dividend._digits, divisor._digits, out List<uint> quotientDigits, out List<uint> remainderDigits);
        remainder = new BigInteger(dividend._sign, remainderDigits);
        return new BigInteger(dividend._sign * divisor._sign, quotientDigits);
    }

    public static BigInteger Abs(BigInteger value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.IsZero ? Zero : new BigInteger(1, new List<uint>(value._digits));
    }

    public int CompareTo(BigInteger? other)
    {
        if (other is null)
            return 1;

        if (_sign != other._sign)
            return _sign.CompareTo(other._sign);

        if (_sign == 0)
            return 0;

        int comparison = CompareMagnitude(_digits, other._digits);
        return _sign > 0 ? comparison : -comparison;
    }

    public bool Equals(BigInteger? other)
    {
        if (other is null)
            return false;

        if (_sign != other._sign || _digits.Count != other._digits.Count)
            return false;

        for (int i = 0; i < _digits.Count; i++)
        {
            if (_digits[i] != other._digits[i])
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj) => obj is BigInteger other && Equals(other);

    public override int GetHashCode()
    {
        HashCode hash = new();
        hash.Add(_sign);

        foreach (uint digit in _digits)
            hash.Add(digit);

        return hash.ToHashCode();
    }

    public override string ToString()
    {
        if (IsZero)
            return "0";

        StringBuilder builder = new();

        if (IsNegative)
            builder.Append('-');

        builder.Append(_digits[^1].ToString(CultureInfo.InvariantCulture));

        for (int i = _digits.Count - 2; i >= 0; i--)
            builder.Append(_digits[i].ToString("D9", CultureInfo.InvariantCulture));

        return builder.ToString();
    }

    public static bool operator ==(BigInteger? left, BigInteger? right) => Equals(left, right);

    public static bool operator !=(BigInteger? left, BigInteger? right) => !Equals(left, right);

    public static bool operator <(BigInteger left, BigInteger right) => left.CompareTo(right) < 0;

    public static bool operator >(BigInteger left, BigInteger right) => left.CompareTo(right) > 0;

    public static bool operator <=(BigInteger left, BigInteger right) => left.CompareTo(right) <= 0;

    public static bool operator >=(BigInteger left, BigInteger right) => left.CompareTo(right) >= 0;

    private static List<uint> CreateDigits(ulong value)
    {
        List<uint> digits = [];

        while (value > 0)
        {
            digits.Add((uint)(value % Base));
            value /= Base;
        }

        return digits;
    }

    private static List<uint> AddMagnitudes(IReadOnlyList<uint> left, IReadOnlyList<uint> right)
    {
        int length = Math.Max(left.Count, right.Count);
        List<uint> result = new(length + 1);
        uint carry = 0;

        for (int i = 0; i < length; i++)
        {
            ulong sum = (ulong)(i < left.Count ? left[i] : 0)
                      + (i < right.Count ? right[i] : 0)
                      + carry;

            result.Add((uint)(sum % Base));
            carry = (uint)(sum / Base);
        }

        if (carry > 0)
            result.Add(carry);

        return result;
    }

    private static List<uint> SubtractMagnitudes(IReadOnlyList<uint> left, IReadOnlyList<uint> right)
    {
        List<uint> result = new(left.Count);
        long borrow = 0;

        for (int i = 0; i < left.Count; i++)
        {
            long difference = left[i] - borrow - (i < right.Count ? right[i] : 0);

            if (difference < 0)
            {
                difference += Base;
                borrow = 1;
            }
            else
            {
                borrow = 0;
            }

            result.Add((uint)difference);
        }

        return result;
    }

    private static List<uint> MultiplyMagnitudes(IReadOnlyList<uint> left, IReadOnlyList<uint> right)
    {
        List<uint> result = new(left.Count + right.Count);

        for (int i = 0; i < left.Count + right.Count; i++)
            result.Add(0);

        for (int i = 0; i < left.Count; i++)
        {
            ulong carry = 0;

            for (int j = 0; j < right.Count; j++)
            {
                ulong current = (ulong)left[i] * right[j] + result[i + j] + carry;
                result[i + j] = (uint)(current % Base);
                carry = current / Base;
            }

            int index = i + right.Count;

            while (carry > 0)
            {
                if (index == result.Count)
                    result.Add(0);

                ulong current = result[index] + carry;
                result[index] = (uint)(current % Base);
                carry = current / Base;
                index++;
            }
        }

        return result;
    }

    private static void DivideMagnitudes(
        IReadOnlyList<uint> dividend,
        IReadOnlyList<uint> divisor,
        out List<uint> quotient,
        out List<uint> remainder)
    {
        int m = dividend.Count;
        int n = divisor.Count;

        if (m == 0)
        {
            quotient = [];
            remainder = [];
            return;
        }

        if (n == 0)
            throw new DivideByZeroException("Деление на ноль.");

        if (m < n || CompareMagnitude(dividend, divisor) < 0)
        {
            quotient = [];
            remainder = new List<uint>(dividend);
            return;
        }

        if (n == 1)
        {
            uint single = divisor[0];
            uint[] singleQuotient = new uint[m];
            ulong carry = 0;

            for (int i = m - 1; i >= 0; i--)
            {
                ulong current = carry * Base + dividend[i];
                singleQuotient[i] = (uint)(current / single);
                carry = current % single;
            }

            quotient = new List<uint>(singleQuotient);
            remainder = carry == 0 ? [] : [(uint)carry];
            return;
        }

        uint normalization = (uint)(Base / ((ulong)divisor[n - 1] + 1));
        uint[] u = new uint[m + 1];
        ulong normalizeCarry = 0;

        for (int i = 0; i < m; i++)
        {
            ulong current = (ulong)dividend[i] * normalization + normalizeCarry;
            u[i] = (uint)(current % Base);
            normalizeCarry = current / Base;
        }

        u[m] = (uint)normalizeCarry;

        uint[] v = new uint[n];
        normalizeCarry = 0;

        for (int i = 0; i < n; i++)
        {
            ulong current = (ulong)divisor[i] * normalization + normalizeCarry;
            v[i] = (uint)(current % Base);
            normalizeCarry = current / Base;
        }

        uint[] quotientDigits = new uint[m - n + 1];
        ulong topDivisor = v[n - 1];
        ulong nextDivisor = v[n - 2];

        for (int j = m - n; j >= 0; j--)
        {
            ulong numerator = (ulong)u[j + n] * Base + u[j + n - 1];
            ulong qhat = numerator / topDivisor;
            ulong rhat = numerator % topDivisor;

            while (qhat >= Base || qhat * nextDivisor > rhat * Base + u[j + n - 2])
            {
                qhat--;
                rhat += topDivisor;

                if (rhat >= Base)
                    break;
            }

            ulong multiplyCarry = 0;
            long borrow = 0;

            for (int i = 0; i < n; i++)
            {
                ulong product = qhat * v[i] + multiplyCarry;
                multiplyCarry = product / Base;
                long difference = (long)u[j + i] - (long)(product % Base) - borrow;
                borrow = difference < 0 ? 1 : 0;

                if (difference < 0)
                    difference += Base;

                u[j + i] = (uint)difference;
            }

            long top = (long)u[j + n] - (long)multiplyCarry - borrow;

            if (top < 0)
            {
                u[j + n] = (uint)(top + Base);
                long addCarry = 0;

                for (int i = 0; i < n; i++)
                {
                    long sum = (long)u[j + i] + v[i] + addCarry;
                    addCarry = sum >= Base ? 1 : 0;

                    if (sum >= Base)
                        sum -= Base;

                    u[j + i] = (uint)sum;
                }

                u[j + n] = (uint)(u[j + n] + addCarry);
                qhat--;
            }
            else
            {
                u[j + n] = (uint)top;
            }

            quotientDigits[j] = (uint)qhat;
        }

        quotient = new List<uint>(quotientDigits);

        uint[] remainderDigits = new uint[n];
        ulong denormalizeCarry = 0;

        for (int i = n - 1; i >= 0; i--)
        {
            ulong current = denormalizeCarry * Base + u[i];
            remainderDigits[i] = (uint)(current / normalization);
            denormalizeCarry = current % normalization;
        }

        remainder = new List<uint>(remainderDigits);
    }

    private static int CompareMagnitude(IReadOnlyList<uint> left, IReadOnlyList<uint> right)
    {
        if (left.Count != right.Count)
            return left.Count.CompareTo(right.Count);

        for (int i = left.Count - 1; i >= 0; i--)
        {
            int comparison = left[i].CompareTo(right[i]);

            if (comparison != 0)
                return comparison;
        }

        return 0;
    }
}
