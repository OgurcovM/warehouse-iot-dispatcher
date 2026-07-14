using WarehouseIoT.Domain;
using WarehouseIoT.Features.Dispatching;
using WarehouseIoT.Infrastructure;
using WarehouseIoT.Tests.Testing;

namespace WarehouseIoT.Tests;

public sealed class DispatchServiceTests : ITestCase
{
    public string Name => "Диспетчеризация создает недублирующиеся задания по событиям склада";

    public void Run()
    {
        var state = SeedData.Create();
        state.Products[0].Quantity = state.Products[0].ReorderLevel;
        state.Devices[0].IsOnline = false;
        state.Devices[1].BatteryPercent = 10;
        var service = new DispatchService(state);

        var created = service.GenerateAutomaticTasks();
        TestAssert.True(created >= 3, "Не созданы задания по дефициту, потере связи и разряду батареи");
        TestAssert.True(
            service.GetTasks().Any(task => task.Priority == TaskPriority.Critical),
            "Потеря связи не создала критическое задание");

        var duplicateCount = service.GenerateAutomaticTasks();
        TestAssert.Equal(0, duplicateCount, "Созданы дубликаты активных автоматических заданий");

        var manual = service.CreateManual("Инвентаризация ячейки A-01-01", TaskPriority.Normal);
        service.ChangeState(manual.Id, TaskState.InProgress);
        service.ChangeState(manual.Id, TaskState.Completed);
        TestAssert.Equal(TaskState.Completed, manual.State, "Задание не прошло жизненный цикл");
    }
}
