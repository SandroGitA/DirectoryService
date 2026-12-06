namespace DirectoryService.Domain;

public class Position
{
    public Guid Id { get; private set; }

    public Name Name { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    private Position()
    {
    }

    private Position(Name name)
    {
        Id = Guid.CreateVersion7();
        Name = name;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static Position CreatePosition(string name)
    {
        var createdName = Name.CreateName(name);
        return new Position(createdName);
    }
}
