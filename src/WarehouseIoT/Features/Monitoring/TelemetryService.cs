using WarehouseIoT.Domain;

namespace WarehouseIoT.Features.Monitoring;

public sealed class TelemetryService(WarehouseState state)
{
    public const double MinimumTemperature = 5.0;
    public const double MaximumTemperature = 25.0;
    public const double MinimumHumidity = 30.0;
    public const double MaximumHumidity = 65.0;
    public const int MinimumBattery = 20;

    public IReadOnlyList<IoTDevice> GetDevices() =>
        state.Devices.OrderBy(device => device.Zone).ThenBy(device => device.Id).ToArray();

    public IoTDevice Find(string id) =>
        state.Devices.FirstOrDefault(device =>
            device.Id.Equals(id, StringComparison.OrdinalIgnoreCase))
        ?? throw new KeyNotFoundException($"Устройство {id} не зарегистрировано.");

    public void AcceptTelemetry(
        string deviceId,
        double temperature,
        double humidity,
        int battery,
        DateTimeOffset? timestamp = null)
    {
        if (temperature is < -50 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(temperature), "Недопустимая температура.");
        }

        if (humidity is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(humidity), "Влажность должна быть от 0 до 100 %.");
        }

        if (battery is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(battery), "Заряд должен быть от 0 до 100 %.");
        }

        var device = Find(deviceId);
        device.TemperatureCelsius = temperature;
        device.HumidityPercent = humidity;
        device.BatteryPercent = battery;
        device.LastSeen = timestamp ?? DateTimeOffset.Now;
        device.IsOnline = true;
    }

    public void SimulateCycle(int seed)
    {
        var random = new Random(seed);
        foreach (var device in state.Devices)
        {
            device.IsOnline = random.NextDouble() >= 0.08;
            if (!device.IsOnline)
            {
                continue;
            }

            device.TemperatureCelsius = Math.Round(device.TemperatureCelsius + random.NextDouble() * 4 - 2, 1);
            device.HumidityPercent = Math.Round(Math.Clamp(device.HumidityPercent + random.NextDouble() * 8 - 4, 0, 100), 1);
            device.BatteryPercent = Math.Max(0, device.BatteryPercent - random.Next(0, 3));
            device.LastSeen = DateTimeOffset.Now;
        }
    }

    public IReadOnlyList<DeviceAlert> GetAlerts()
    {
        var alerts = new List<DeviceAlert>();
        foreach (var device in state.Devices)
        {
            if (!device.IsOnline)
            {
                alerts.Add(new DeviceAlert(device, AlertSeverity.Critical, "нет связи с устройством"));
                continue;
            }

            if (device.TemperatureCelsius < MinimumTemperature || device.TemperatureCelsius > MaximumTemperature)
            {
                alerts.Add(new DeviceAlert(
                    device,
                    AlertSeverity.Critical,
                    $"температура {device.TemperatureCelsius:F1} °C вне диапазона {MinimumTemperature:F0}–{MaximumTemperature:F0} °C"));
            }

            if (device.HumidityPercent < MinimumHumidity || device.HumidityPercent > MaximumHumidity)
            {
                alerts.Add(new DeviceAlert(
                    device,
                    AlertSeverity.Warning,
                    $"влажность {device.HumidityPercent:F1} % вне диапазона {MinimumHumidity:F0}–{MaximumHumidity:F0} %"));
            }

            if (device.BatteryPercent <= MinimumBattery)
            {
                alerts.Add(new DeviceAlert(
                    device,
                    AlertSeverity.Warning,
                    $"низкий заряд батареи: {device.BatteryPercent} %"));
            }
        }

        return alerts;
    }
}

