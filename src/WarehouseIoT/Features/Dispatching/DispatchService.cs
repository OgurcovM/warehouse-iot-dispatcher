using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Dispatching;

public sealed class DispatchService(WarehouseState state)
{
    public IReadOnlyList<DispatchTask> GetTasks(bool includeCompleted = false) =>
        state.Tasks
            .Where(task => includeCompleted || task.State != TaskState.Completed)
            .OrderByDescending(task => task.Priority)
            .ThenBy(task => task.CreatedAt)
            .ToArray();

    public int GenerateAutomaticTasks()
    {
        var created = 0;
        foreach (var product in state.Products.Where(product => product.Quantity <= product.ReorderLevel))
        {
            created += TryCreate(
                DispatchTaskType.Replenishment,
                TaskPriority.High,
                $"Пополнить запас «{product.Name}» ({product.Sku}): остаток {product.Quantity}, точка заказа {product.ReorderLevel}.",
                $"stock:{product.Sku}");
        }

        foreach (var device in state.Devices)
        {
            if (!device.IsOnline)
            {
                created += TryCreate(
                    DispatchTaskType.DeviceMaintenance,
                    TaskPriority.Critical,
                    $"Восстановить связь с датчиком {device.Id} в зоне «{device.Zone}».",
                    $"offline:{device.Id}");
                continue;
            }

            if (device.TemperatureCelsius is < 5.0 or > 25.0)
            {
                created += TryCreate(
                    DispatchTaskType.ClimateInspection,
                    TaskPriority.Critical,
                    $"Проверить климат в зоне «{device.Zone}»: {device.TemperatureCelsius:F1} °C.",
                    $"temperature:{device.Id}");
            }

            if (device.HumidityPercent is < 30.0 or > 65.0)
            {
                created += TryCreate(
                    DispatchTaskType.ClimateInspection,
                    TaskPriority.High,
                    $"Проверить влажность в зоне «{device.Zone}»: {device.HumidityPercent:F1} %.",
                    $"humidity:{device.Id}");
            }

            if (device.BatteryPercent <= 20)
            {
                created += TryCreate(
                    DispatchTaskType.DeviceMaintenance,
                    TaskPriority.High,
                    $"Заменить батарею датчика {device.Id}: заряд {device.BatteryPercent} %.",
                    $"battery:{device.Id}");
            }
        }

        return created;
    }

    public DispatchTask CreateManual(string description, TaskPriority priority)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Описание задания не может быть пустым.", nameof(description));
        }

        var task = new DispatchTask
        {
            Type = DispatchTaskType.InventoryOperation,
            Priority = priority,
            Description = description.Trim()
        };
        state.Tasks.Add(task);
        return task;
    }

    public void ChangeState(Guid id, TaskState newState)
    {
        var task = state.Tasks.FirstOrDefault(item => item.Id == id)
            ?? throw new KeyNotFoundException("Задание не найдено.");

        if (task.State == TaskState.Completed && newState != TaskState.Completed)
        {
            throw new InvalidOperationException("Завершенное задание нельзя вернуть в работу.");
        }

        task.State = newState;
    }

    private int TryCreate(
        DispatchTaskType type,
        TaskPriority priority,
        string description,
        string sourceKey)
    {
        var alreadyActive = state.Tasks.Any(task =>
            task.SourceKey == sourceKey && task.State != TaskState.Completed);
        if (alreadyActive)
        {
            return 0;
        }

        state.Tasks.Add(new DispatchTask
        {
            Type = type,
            Priority = priority,
            Description = description,
            SourceKey = sourceKey
        });
        return 1;
    }
}

