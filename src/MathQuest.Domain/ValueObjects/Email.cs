using System.Text.RegularExpressions;

namespace MathQuest.Domain.ValueObjects;

public sealed record Email
{
    private static readonly Regex Pattern =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            throw new ArgumentException("Invalid email format.", nameof(raw));

        // 앞뒤 공백 제거 후 검사
        var trimmed = raw.Trim();

        if (!Pattern.IsMatch(trimmed))
            throw new ArgumentException("Invalid email format.", nameof(raw));

        // 이메일 소문자/정규화
        return new Email(trimmed.ToLowerInvariant());
    }

    public override string ToString() => Value;
}