namespace WarehouseIoT.Domain;

public sealed class WarehouseState
{
    public List<Product> Products { get; init; } = [];

    public List<IoTDevice> Devices { get; init; } = [];

    public List<DispatchTask> Tasks { get; init; } = [];
}

