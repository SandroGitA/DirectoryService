namespace DirectoryService.Domain;

public class Location
{
    public Guid Id { get; private set; }

    public Name Name { get; private set; }

    public string Address { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime UpdatedAt { get; private set; }

    private Location()
    {
    }

    private Location(Name name, string address)
    {
        Id = Guid.CreateVersion7();
        Name = name;
        Address = address;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public static Location CreateLocation(string name, string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Адрес не должен быть пустым или состоять только из пробелов.", nameof(address));

        var createdName = Name.CreateName(name);

        return new Location(createdName, address);
    }
}
