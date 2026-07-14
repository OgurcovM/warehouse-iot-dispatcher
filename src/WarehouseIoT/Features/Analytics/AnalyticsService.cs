using WarehouseIoT.Domain;
using WarehouseIoT.Features.Monitoring;

namespace WarehouseIoT.Features.Analytics;

public sealed class AnalyticsService(WarehouseState state)
{
    public WarehouseMetrics Calculate()
    {
        var telemetryAlerts = new TelemetryService(state).GetAlerts().Count;
        var activeTasks = state.Tasks.Where(task => task.State != TaskState.Completed).ToArray();
        return new WarehouseMetrics(
            state.Products.Count,
            state.Products.Sum(product => product.Quantity),
            state.Products.Count(product => product.Quantity <= product.ReorderLevel),
            state.Devices.Count(device => device.IsOnline),
            state.Devices.Count,
            telemetryAlerts,
            activeTasks.Length,
            activeTasks.Count(task => task.Priority == TaskPriority.Critical));
    }
}

