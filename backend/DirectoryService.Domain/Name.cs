namespace DirectoryService.Domain;

public sealed record Name
{
    public string Value { get; }

    private Name(string value)
    {
        Value = value;
    }

    public static Name CreateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не должно быть пустым или состоять только из пробелов.", nameof(name));

        return new Name(name);
    }
}
