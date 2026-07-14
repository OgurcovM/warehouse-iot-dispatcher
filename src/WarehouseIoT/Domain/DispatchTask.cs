namespace WarehouseIoT.Domain;

public sealed class DispatchTask
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required DispatchTaskType Type { get; init; }

    public required TaskPriority Priority { get; init; }

    public required string Description { get; init; }

    public TaskState State { get; set; } = TaskState.New;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.Now;

    public string? SourceKey { get; init; }
}

public enum DispatchTaskType
{
    Replenishment,
    ClimateInspection,
    DeviceMaintenance,
    InventoryOperation
}

public enum TaskPriority
{
    Low,
    Normal,
    High,
    Critical
}

public enum TaskState
{
    New,
    InProgress,
    Completed
}

