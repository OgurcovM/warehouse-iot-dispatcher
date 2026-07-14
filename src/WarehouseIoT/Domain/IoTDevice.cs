namespace WarehouseIoT.Domain;

public sealed class IoTDevice
{
    public required string Id { get; init; }

    public required string Zone { get; init; }

    public double TemperatureCelsius { get; set; }

    public double HumidityPercent { get; set; }

    public int BatteryPercent { get; set; }

    public DateTimeOffset LastSeen { get; set; }

    public bool IsOnline { get; set; }
}

