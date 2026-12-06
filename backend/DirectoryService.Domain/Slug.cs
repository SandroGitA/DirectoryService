using System.Text.RegularExpressions;

namespace DirectoryService.Domain;

public sealed record Slug
{
    public string Value { get; }

    private Slug(string value)
    {
        Value = value;
    }

    public static Slug CreateSlug(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Slug обязателен.", nameof(value));

        if (!Regex.IsMatch(value, @"\A[a-z0-9]+(?:-[a-z0-9]+)*\z"))
            throw new ArgumentException("Некорректный формат slug.", nameof(value));

        return new Slug(value);
    }
}