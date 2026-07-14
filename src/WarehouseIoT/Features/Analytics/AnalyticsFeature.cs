using WarehouseIoT.Core;

namespace WarehouseIoT.Features.Analytics;

public sealed class AnalyticsFeature : IMenuFeature
{
    public int Order => 40;

    public string Title => "Сводная панель и отчетность";

    public string Description => "Ключевые показатели остатков, датчиков, отклонений и активных заданий.";

    public void Execute(WarehouseContext context)
    {
        ConsoleUi.Header("Сводная панель склада");
        var metrics = new AnalyticsService(context.State).Calculate();
        Console.WriteLine($"Товарных позиций:             {metrics.ProductPositions,8}");
        Console.WriteLine($"Единиц товара:                {metrics.TotalUnits,8}");
        Console.WriteLine($"Позиций ниже точки заказа:    {metrics.LowStockPositions,8}");
        Console.WriteLine($"Датчиков в сети:              {metrics.OnlineDevices,3} из {metrics.TotalDevices}");
        Console.WriteLine($"Отклонений телеметрии:        {metrics.TelemetryAlerts,8}");
        Console.WriteLine($"Активных заданий:             {metrics.ActiveTasks,8}");
        Console.WriteLine($"Критических заданий:          {metrics.CriticalTasks,8}");
        ConsoleUi.WaitForKey();
    }
}

