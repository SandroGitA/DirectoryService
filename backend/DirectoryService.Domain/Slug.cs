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
            throw new ArgumentException("Slug не должен быть пустым или состоять только из пробелов.", nameof(value));

        if (!Regex.IsMatch(value, @"\A[a-z0-9]+(?:-[a-z0-9]+)*\z"))
            throw new ArgumentException("Slug должен содержать только строчные латинские буквы и цифры, разделённые одиночными дефисами. Дефис в начале или конце недопустим.", nameof(value));

        return new Slug(value);
    }
}
