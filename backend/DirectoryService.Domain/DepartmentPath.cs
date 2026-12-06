namespace DirectoryService.Domain;

public sealed record DepartmentPath
{
    public string Value { get; }

    private DepartmentPath(string value)
    {
        Value = value;
    }

    public static DepartmentPath Create(Slug slug, DepartmentPath? parentPath = null)
    {
        ArgumentNullException.ThrowIfNull(slug);

        var value = parentPath is null
            ? slug.Value
            : $"{parentPath.Value}/{slug.Value}";

        return new DepartmentPath(value);
    }
}
