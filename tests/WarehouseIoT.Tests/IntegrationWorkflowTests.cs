using WarehouseIoT.Features.Analytics;
using WarehouseIoT.Features.Dispatching;
using WarehouseIoT.Features.Inventory;
using WarehouseIoT.Features.Monitoring;
using WarehouseIoT.Infrastructure;
using WarehouseIoT.Tests.Testing;

namespace WarehouseIoT.Tests;

public sealed class IntegrationWorkflowTests : ITestCase
{
    public string Name => "Интеграционный сценарий связывает склад, IoT-событие и диспетчерское задание";

    public void Run()
    {
        var state = SeedData.Create();
        var inventory = new InventoryService(state);
        var telemetry = new TelemetryService(state);
        var dispatch = new DispatchService(state);

        var product = inventory.FindBySku("SKU-2001");
        inventory.Issue(product.Sku, 2);
        telemetry.AcceptTelemetry("TH-B02", 29.7, 71.0, 15);
        var created = dispatch.GenerateAutomaticTasks();
        var metrics = new AnalyticsService(state).Calculate();

        TestAssert.True(created >= 4, "Комплексные отклонения не сформировали набор заданий");
        TestAssert.True(metrics.LowStockPositions >= 1, "Сводка не отражает дефицит");
        TestAssert.True(metrics.TelemetryAlerts >= 3, "Сводка не отражает телеметрические отклонения");
        TestAssert.True(metrics.ActiveTasks >= created, "Сводка не отражает активные задания");
    }
}
