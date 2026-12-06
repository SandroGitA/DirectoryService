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
        if (slug is null)
            throw new ArgumentNullException(nameof(slug), "Для построения пути подразделения необходимо передать slug.");

        var value = parentPath is null
            ? slug.Value
            : $"{parentPath.Value}/{slug.Value}";

        return new DepartmentPath(value);
    }
}
