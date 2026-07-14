using WarehouseIoT.Core;
using WarehouseIoT.Features.Analytics;
using WarehouseIoT.Features.Dispatching;
using WarehouseIoT.Features.Inventory;
using WarehouseIoT.Features.Monitoring;

namespace WarehouseIoT.Features;

public sealed class DemoScenario : IDemoScenario
{
    public void Run(WarehouseContext context)
    {
        var inventory = new InventoryService(context.State);
        var telemetry = new TelemetryService(context.State);
        var dispatch = new DispatchService(context.State);

        Console.WriteLine("WAREHOUSE IoT DISPATCHER — ДЕМОНСТРАЦИОННЫЙ СЦЕНАРИЙ");
        Console.WriteLine(new string('=', 62));
        Console.WriteLine($"Исходных товарных позиций: {inventory.GetAll().Count}");
        Console.WriteLine($"Подключенных датчиков: {telemetry.GetDevices().Count}\n");

        var gateway = inventory.FindBySku("SKU-2001");
        inventory.Issue(gateway.Sku, 2);
        Console.WriteLine($"[СКЛАД] Отгружено 2 шт. «{gateway.Name}». Остаток: {gateway.Quantity}.");

        telemetry.AcceptTelemetry("TH-B02", 29.7, 71.0, 15);
        Console.WriteLine("[IOT] Приняты показания TH-B02: 29,7 °C; 71,0 %; батарея 15 %.");

        var alertCount = telemetry.GetAlerts().Count;
        var createdTasks = dispatch.GenerateAutomaticTasks();
        Console.WriteLine($"[АНАЛИЗ] Выявлено отклонений телеметрии: {alertCount}.");
        Console.WriteLine($"[ДИСПЕТЧЕР] Автоматически создано заданий: {createdTasks}.\n");

        var metrics = new AnalyticsService(context.State).Calculate();
        Console.WriteLine("ИТОГОВАЯ СВОДКА");
        Console.WriteLine($"  позиции ниже точки заказа: {metrics.LowStockPositions}");
        Console.WriteLine($"  активные задания:          {metrics.ActiveTasks}");
        Console.WriteLine($"  критические задания:       {metrics.CriticalTasks}");
        Console.WriteLine($"  датчики в сети:            {metrics.OnlineDevices} из {metrics.TotalDevices}");
        Console.WriteLine("\nСценарий выполнен успешно. Состояние сохранено в JSON.");
    }
}

