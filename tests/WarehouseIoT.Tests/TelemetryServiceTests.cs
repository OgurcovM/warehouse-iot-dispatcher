using WarehouseIoT.Features.Monitoring;
using WarehouseIoT.Infrastructure;
using WarehouseIoT.Tests.Testing;

namespace WarehouseIoT.Tests;

public sealed class TelemetryServiceTests : ITestCase
{
    public string Name => "IoT-мониторинг принимает телеметрию и выявляет пороговые отклонения";

    public void Run()
    {
        var state = SeedData.Create();
        var service = new TelemetryService(state);
        var device = state.Devices[0];
        var timestamp = new DateTimeOffset(2026, 7, 14, 12, 0, 0, TimeSpan.Zero);

        service.AcceptTelemetry(device.Id, 31.5, 72.0, 12, timestamp);
        TestAssert.Equal(31.5, device.TemperatureCelsius, "Температура не обновлена");
        TestAssert.Equal(timestamp, device.LastSeen, "Метка времени не обновлена");

        var alerts = service.GetAlerts().Where(alert => alert.Device.Id == device.Id).ToArray();
        TestAssert.Equal(3, alerts.Length, "Не выявлены температура, влажность и заряд");
        TestAssert.True(
            alerts.Any(alert => alert.Severity == AlertSeverity.Critical),
            "Критическое температурное отклонение не классифицировано");

        TestAssert.Throws<ArgumentOutOfRangeException>(
            () => service.AcceptTelemetry(device.Id, 20, 101, 50),
            "Принята физически некорректная влажность");
    }
}
