namespace DirectoryService.Domain;

public class Department
{
    public Guid Id { get; private set; }

    public Name Name { get; private set; }

    public Slug Slug { get; private set; }

    public DepartmentPath Path { get; private set; }

    public Guid? ParentId { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    private Department()
    {
    }

    private Department(Name name, DepartmentPath path, Slug slug, Guid? parentId = null)
    {
        Id = Guid.CreateVersion7();
        Name = name;
        Path = path;
        Slug = slug;
        ParentId = parentId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static Department CreateDepartment(string name, string slug, Department? parent = null)
    {
        var createName = Name.CreateName(name);
        var createdSlug = Slug.CreateSlug(slug);

        var path = DepartmentPath.Create(createdSlug, parent?.Path);

        var parentId = parent?.Id;

        return new Department(createName, path, createdSlug, parentId);
    }
}
