namespace DirectoryService.Domain;

public class DepartmentLocation
{
    public Guid Id { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Guid LocationId { get; private set; }

    private DepartmentLocation()
    {
    }

    private DepartmentLocation(Guid departmentId, Guid locationId)
    {
        Id = Guid.NewGuid();
        DepartmentId = departmentId;
        LocationId = locationId;
    }

    public static DepartmentLocation CreateDepartmentLocation(Guid departmentId, Guid locationId)
    {
        if (departmentId == Guid.Empty)
            throw new ArgumentException("Идентификатор подразделения не должен быть пустым.", nameof(departmentId));
        if (locationId == Guid.Empty)
            throw new ArgumentException("Идентификатор локации не должен быть пустым.", nameof(locationId));

        return new DepartmentLocation(departmentId, locationId);
    }
}
