namespace WarehouseIoT.Features.Analytics;

public sealed record WarehouseMetrics(
    int ProductPositions,
    int TotalUnits,
    int LowStockPositions,
    int OnlineDevices,
    int TotalDevices,
    int TelemetryAlerts,
    int ActiveTasks,
    int CriticalTasks);

