using System;
using System.Text.RegularExpressions;

namespace MotorcycleManagementApi.Domain.ValueObjects;

public readonly struct Cnpj : IEquatable<Cnpj>
{
    public string Value { get; }

    public Cnpj(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("CNPJ is required.", nameof(value));

        var digits = OnlyDigits(value);
        if (digits.Length != 14)
            throw new ArgumentException("CNPJ must have 14 digits.", nameof(value));

        // Basic repeated digits check
        if (new string(digits[0], 14) == digits)
            throw new ArgumentException("Invalid CNPJ.", nameof(value));

        // Optionally implement full CNPJ check digit validation.
        Value = Format(digits);
    }

    public static string OnlyDigits(string input) => Regex.Replace(input, "[^0-9]", "");

    private static string Format(string digits)
        => $"{digits[..2]}.{digits.Substring(2,3)}.{digits.Substring(5,3)}/{digits.Substring(8,4)}-{digits.Substring(12,2)}";

    public override string ToString() => Value;

    public bool Equals(Cnpj other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
    public override bool Equals(object? obj) => obj is Cnpj other && Equals(other);
    public override int GetHashCode() => Value.GetHashCode(StringComparison.Ordinal);

    public static implicit operator string(Cnpj cnpj) => cnpj.Value;
}