namespace DirectoryService.Domain;

public class DepartmentPosition
{
    public Guid Id { get; private set; }
    public Guid DepartmentId { get; private set; }
    public Guid PositionId { get; private set; }

    private DepartmentPosition()
    {
    }

    private DepartmentPosition(Guid departmentId, Guid positionId)
    {
        Id = Guid.NewGuid();
        DepartmentId = departmentId;
        PositionId = positionId;
    }

    public static DepartmentPosition CreateDepartmentPosition(Guid departmentId, Guid positionId)
    {
        if (departmentId == Guid.Empty)
            throw new ArgumentException("Идентификатор подразделения не должен быть пустым.", nameof(departmentId));
        
        if (positionId == Guid.Empty)
            throw new ArgumentException("Идентификатор должности не должен быть пустым.", nameof(positionId));
        
        return new DepartmentPosition(departmentId, positionId);
    }
}
