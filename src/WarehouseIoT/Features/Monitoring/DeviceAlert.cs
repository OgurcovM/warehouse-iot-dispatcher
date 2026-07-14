using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Monitoring;

public sealed record DeviceAlert(
    IoTDevice Device,
    AlertSeverity Severity,
    string Message);

public enum AlertSeverity
{
    Warning,
    Critical
}

